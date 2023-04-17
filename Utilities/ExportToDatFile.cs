using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lkq.Utilities.PGWTruckload
{
    public static class ExportToDatFile
    {
        public static void ExportToTextFile<T>(IEnumerable<T> data, string filePath)
        {
            using (var sw = File.CreateText(filePath))
            {
                var plist = typeof(T).GetProperties().Where(p => p.CanRead && (p.PropertyType.IsValueType || p.PropertyType == typeof(string)) && p.GetIndexParameters().Length == 0).ToList();
                if (plist.Count > 0)
                {
                    //If you want to add header in text file then uncommand below line
                    // sw.WriteLine(string.Join(",", plist.Select(p => p.Name)));
                    foreach (var item in data)
                    {
                        var values = new List<object>();
                        foreach (var p in plist) values.Add(p.GetValue(item, null));
                        sw.WriteLine(string.Join(",", values));
                    }
                }
            }
        }

        public static bool ExportToPrnFile<T>(IEnumerable<T> data, string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    using (var sw = File.AppendText(filePath))
                    {
                        var plist = typeof(T).GetProperties().Where(p => p.CanRead && (p.PropertyType.IsValueType || p.PropertyType == typeof(string)) && p.GetIndexParameters().Length == 0).ToList();
                        if (plist.Count > 0)
                        {
                            //If you want to add header in text file then uncommand below line
                            // sw.WriteLine(string.Join(",", plist.Select(p => p.Name)));                        
                            foreach (var item in data)
                            {
                                var values = new List<object>();
                                foreach (var p in plist)
                                    if (p.Name != "OrderQty")
                                        values.Add(p.GetValue(item, null));
                                sw.WriteLine(string.Join("", values));
                            }
                            return true;
                        }
                    }
                }
                else
                {
                    using (var sw = File.CreateText(filePath))
                    {
                        var plist = typeof(T).GetProperties().Where(p => p.CanRead && (p.PropertyType.IsValueType || p.PropertyType == typeof(string)) && p.GetIndexParameters().Length == 0).ToList();
                        if (plist.Count > 0)
                        {
                            //If you want to add header in text file then uncommand below line
                            // sw.WriteLine(string.Join(",", plist.Select(p => p.Name)));
                            foreach (var item in data)
                            {
                                var values = new List<object>();
                                foreach (var p in plist)
                                    if (p.Name != "OrderQty")
                                        values.Add(p.GetValue(item, null));
                                sw.WriteLine(string.Join("", values));
                            }
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return false;
        }
    }
}
