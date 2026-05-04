using PFPME.Helpers.Enums;
using System.Data;

namespace PFPME.Helpers
{
    public class SaveDbResult
    {
        public SaveDbResult() { }

        public DbResult DbResult { get; set; }

        private DataException? _dataException;
        public DataException? DataException
        {
            get
            {
                if (DbResult == DbResult.SUCCES)
                    return null;

                return _dataException;
            }
            set
            {
                _dataException = value;
            }
        }
    }
}