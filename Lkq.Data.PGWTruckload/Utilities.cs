using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using SendGrid.Helpers.Mail;
using SendGrid;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Lkq.Data.PGWTruckload
{
    public enum OracleArraySize
    {
        SmallList = 2,
        LongList = 4
    }
    public static  class Utilities
    {
        public static string GetConnectionStringFormatted(string connStr)
        {

            connStr = connStr.Length == 0 ? "AppBOCSDBConn" : connStr;
            connStr = Environment.GetEnvironmentVariable(connStr, EnvironmentVariableTarget.Machine);

            var userId = connStr.Substring(0, connStr.IndexOf("/"));
            var passwd = connStr.Substring(connStr.IndexOf("/") + 1, connStr.IndexOf("@") - connStr.IndexOf("/") - 1);
            var host = connStr.Substring(connStr.IndexOf("@") + 1, connStr.IndexOf(".") - connStr.IndexOf("@")) + "pgwag.com";
            var database = connStr.Substring(connStr.IndexOf(".") + 1, connStr.Length - connStr.IndexOf(".") - 1);
            return string.Format("Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={0})(PORT=1521))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME = {1})));User Id={2}; Password={3};Validate Connection=true;", host, database, userId, passwd);
        }
        public static DataSet ExecuteDataSet(this OracleCommand cmd, object value, bool includeOutTables = false)
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddObject(value);
            var ds = new DataSet();
            var adapter = new OracleDataAdapter() { SelectCommand = cmd };
            adapter.Fill(ds);

            if (includeOutTables)
            {
                DataTable dt = new DataTable();
                List<List<string>> alldata = new List<List<string>>();
                dt.Clear();
                for (int i = 0; i < cmd.Parameters.Count; i++)
                {
                    if (cmd.Parameters[i].ParameterName.StartsWith("tbl"))
                    {
                        if (cmd.Parameters[i].Value != null)
                        {
                            dt.Columns.Add(cmd.Parameters[i].ParameterName);
                            var col = new List<string>();
                            foreach (dynamic item in (Array)cmd.Parameters[i].Value)
                            {
                                var isnull = (bool)item.IsNull;
                                col.Add(isnull ? string.Empty : item.Value.ToString());
                            }
                            alldata.Add(col);
                        }
                        else
                            alldata.Add(new List<string>());

                    }
                }

                //var allrows = Enumerable.Range(0, alldata.Max(x => x.Count)).Select(x => dt.NewRow());

                //var maxcount = alldata.Max(x => x.Count);
                if (alldata.Count > 0)
                    for (int j = 0; j < alldata[0].Count; j++)
                    {
                        var row = dt.NewRow();
                        for (int k = 0; k < alldata.Count; k++)
                            row[k] = alldata[k][j]; //k < alldata[j].Count ? alldata[j][k] : string.Empty;
                        dt.Rows.Add(row);
                    }
                ds.Tables.Add(dt);
            }

            return ds;


        }

        public static OracleParameterCollection AddObject(this OracleParameterCollection collection, object value)
        {
            if (value != null)
                foreach (var prop in value.GetType().GetProperties())
                    collection.AddWithValue(prop.Name, prop.GetValue(value));

            return collection;
        }
        //only use it if you know column with is no more than 200 and underlying type is numeric, string (or) date. if it is null, just flip it as out param.
        public static OracleParameterCollection AddWithValue(this OracleParameterCollection collection, string name, object value)
        {
            Func<Object, bool> IsNumber = x => x is sbyte || x is byte || x is short || x is ushort || x is int || x is uint || x is long || x is ulong || x is float || x is double || x is decimal;
            Func<Object, bool> IsOut = x => x != null && (new string[] { ">>", "ora-out", "ora-out-param", "out-param" }).Any(y => y == x.ToString());
            Func<Object, bool> Isref = x => x != null && (new string[] { "ref", "[]", "ora-ref" }).Any(y => y == x.ToString());
            Func<string, bool> Isclob = x => x != null && (new string[] { "_is_clob" }).Any(y => x.Contains(y));

            if (Isclob(name))
            {
                collection.Add(new OracleParameter() { ParameterName = name.Replace("_is_clob", ""), OracleDbType = OracleDbType.Clob, Direction = ParameterDirection.Input, Value = value });
                return collection;
            }

            var p = new OracleParameter();
            p.ParameterName = name;
            //check for ref cursor
            if (Isref(value))
            {
                p.Direction = ParameterDirection.Output;
                p.OracleDbType = OracleDbType.RefCursor;
                collection.Add(p);
                return collection;
            }
            //check for associative arrays
            if (name.StartsWith("tbl"))
            {
                p.Direction = ParameterDirection.Output;
                p.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
                Tuple<OracleDbType, OracleArraySize> typesize;
                if (value is OracleArraySize)
                    typesize = new Tuple<OracleDbType, OracleArraySize>(OracleDbType.Varchar2, (OracleArraySize)value);
                else if (value is OracleDbType)
                    typesize = new Tuple<OracleDbType, OracleArraySize>((OracleDbType)value, OracleArraySize.SmallList);
                else if (value is int)
                {
                    int type = (int)value >> 16;
                    int size = (int)value & 0x0000FFFF;
                    if (type > 100 && size < 100)
                        typesize = new Tuple<OracleDbType, OracleArraySize>((OracleDbType)type, (OracleArraySize)size);
                    else
                        typesize = new Tuple<OracleDbType, OracleArraySize>((OracleDbType)size, (OracleArraySize)type);
                }
                else
                    typesize = new Tuple<OracleDbType, OracleArraySize>(OracleDbType.Varchar2, OracleArraySize.SmallList);

                p.OracleDbType = typesize.Item1;
             
                p.Size = typesize.Item2 == OracleArraySize.SmallList ? 5000 : 10000;
                p.ArrayBindSize = Enumerable.Repeat<int>(typesize.Item1 == OracleDbType.Varchar2 ? 5000 : 20, p.Size).ToArray();

                collection.Add(p);
                return collection;
            }

            p.Direction = IsOut(value) ? ParameterDirection.Output : ParameterDirection.Input;
            p.OracleDbType = OracleDbType.Varchar2;
            p.Size = value != null && IsNumber(value) ? 10 : 200;
            if (p.Direction == ParameterDirection.Input)
                p.Value = value;
            collection.Add(p);
            return collection;
        }

       
        public async static Task<bool> SendEmail(string toAddress, string fromAddress, string sub, string body, string attachments = "", string ccAddress = "")
        {
            return await EmailWithSendGrid(toAddress, fromAddress, sub, body, attachments, ccAddress);
        }
        public async static Task<bool> EmailWithSendGrid(string toAddress, string fromAddress, string sub, string body, string attachments, string ccAddress)
        {
            string apiKey = Environment.GetEnvironmentVariable("SendGridApiKey", EnvironmentVariableTarget.Process) + string.Empty;

            if (apiKey == string.Empty)
                apiKey = Environment.GetEnvironmentVariable("SendGridApiKey", EnvironmentVariableTarget.Machine) + string.Empty;
            //var apiKey = "REDACTED";
            var client = new SendGridClient(apiKey);
            var from = new EmailAddress(fromAddress);
            var subject = sub;

            var plainTextContent = "";
            var htmlContent = body;

            var toAddList = toAddress.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries).ToList();
            var to = new EmailAddress(toAddList[0]);
            toAddList.RemoveAt(0);

            var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
            foreach (string toAdd in toAddList)
                msg.AddTo(toAdd);

            if (!String.IsNullOrEmpty(ccAddress))
            {
                string[] ccList = ccAddress.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string cc in ccList)
                    msg.AddCc(cc);
            }
            if (!String.IsNullOrEmpty(attachments))
            {
                string[] attachmentsArr = attachments.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
                string filePathAndName;
                foreach (string file in attachmentsArr)
                {
                    filePathAndName =  file;
                    if (File.Exists(filePathAndName))
                    {
                        string fileName = new FileInfo(file).Name;
                        // byte[] byteData = Encoding.ASCII.GetBytes(File.ReadAllText(file));
                        byte[] byteData = File.ReadAllBytes(filePathAndName);
                        string fileContentsAsBase64 = Convert.ToBase64String(byteData);
                        var attachment = new SendGrid.Helpers.Mail.Attachment
                        {
                            Filename = fileName,
                            Content = fileContentsAsBase64,
                            //Content = Convert.ToBase64String(byteData),
                            Type = "text/plain",
                            // Type = MimeMapping.GetMimeMapping(filePathAndName),
                            //Type = FileExtensionContentTypeProvider().TryGetContentType(fileName, out contentType),
                            Disposition = "attachment"
                        };
                        msg.AddAttachment(attachment);
                    }
                }
            }
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var response = await client.SendEmailAsync(msg);
            return response.IsSuccessStatusCode;
        }
    }
}
