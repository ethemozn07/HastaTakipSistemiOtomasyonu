using System.Data.SqlClient;
namespace HastaTakipSistemi
{
    class frmSqlBaglanti
    {
        string adres = @"Data Source=ethem\SQLEXPRESS;Initial Catalog=db_HastaneYönetim;Integrated Security=True;Encrypt=False;";
        public SqlConnection baglan()
        {
            SqlConnection baglanti = new SqlConnection(adres);
            baglanti.Open();
            return baglanti;
        }
    }
}
