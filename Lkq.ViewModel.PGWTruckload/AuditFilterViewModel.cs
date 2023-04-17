using System;
using System.ComponentModel.DataAnnotations;

namespace Lkq.ViewModel.PGWTruckload
{
    public class AuditFilterViewModel
    {

        private string _userName;
        [MinLength(3)]
        public string UserName { get { return _userName?.ToUpper(); } set { _userName = value?.ToUpper(); } }

        private string _actionType;
        [MinLength(3)]
        public string ActionType { get { return _actionType?.ToUpper(); } set { _actionType = value?.ToUpper(); } }
        public DateTime? TimeStamp { get; set; }
        [MinLength(3)]
        private string _objectType;
        public string ObjectType { get { return _objectType?.ToUpper(); } set { _objectType = value?.ToUpper(); } }
        private string _primaryKey;
        public string PrimaryKey { get { return _primaryKey?.ToUpper(); } set { _primaryKey = value?.ToUpper(); } }
        private string _values;
        public string Values { get { return _values?.ToUpper(); } set { _values = value?.ToUpper(); } }
    }
}
