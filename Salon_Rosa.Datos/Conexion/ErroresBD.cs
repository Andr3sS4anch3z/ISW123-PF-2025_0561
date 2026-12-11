using System;
using System.Data.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Salon_Rosa.Datos
{
    // Traduce los errores de SQLite/EF Core para que la capa de negocios no dependa de ellos
    public static class ErroresBD
    {
        private const int SqliteConstraint = 19;
        private const int ExtUnique = 2067;
        private const int ExtPrimaryKey = 1555;
        private const int ExtForeignKey = 787;
        private const int ExtForeignKeyTrigger = 1811;

        public static bool EsErrorDeBD(Exception ex)
        {
            return ex is DbUpdateException || ex is DbException || ex is InvalidOperationException;
        }

        // Violación de índice único (teléfono o nombre repetido)
        public static bool EsDuplicado(Exception ex)
        {
            var s = Sqlite(ex);
            return s != null && s.SqliteErrorCode == SqliteConstraint &&
                   (s.SqliteExtendedErrorCode == ExtUnique || s.SqliteExtendedErrorCode == ExtPrimaryKey);
        }

        // Violación de llave foránea (registro con citas asociadas)
        public static bool EsLlaveForanea(Exception ex)
        {
            var s = Sqlite(ex);
            return s != null && s.SqliteErrorCode == SqliteConstraint &&
                   (s.SqliteExtendedErrorCode == ExtForeignKey || s.SqliteExtendedErrorCode == ExtForeignKeyTrigger);
        }

        private static SqliteException? Sqlite(Exception? ex)
        {
            while (ex != null)
            {
                if (ex is SqliteException s) return s;
                ex = ex.InnerException;
            }
            return null;
        }
    }
}
