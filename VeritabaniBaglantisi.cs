using System;
using System.Collections.Generic;
using System.Text;

using Npgsql;
namespace vtysproje
{
    public static class VeritabaniBaglantisi
    {
        private static readonly string connString =
            "Host=localhost;Port=5432;Database=EtkinlikBiletleme;Username=postgres;Password=ya060107;";

        public static NpgsqlConnection BaglantiGetir()
        {
            var conn = new NpgsqlConnection(connString);
            conn.Open();
            return conn;
        }
    }
}
