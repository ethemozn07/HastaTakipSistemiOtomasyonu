using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HastaTakipSistemi
{
    public partial class frmİstatistik : Form
    {
        public frmİstatistik()
        {
            InitializeComponent();
        }
        frmSqlBaglanti bgl = new frmSqlBaglanti();

        private void frmİstatistik_Load(object sender, EventArgs e)
        {
            toplamHasta();
            yasOrtalama();
            erkekSayi();
            kadinSayi();
            toplamExSayisi();
        }
        private void toplamHasta()
        {
            SqlCommand toplam = new SqlCommand("select COUNT(*) from tbl_HastaBilgi", bgl.baglan());
            IDataReader dr = toplam.ExecuteReader();
            while (dr.Read())
            {
                lblToplamHasta.Text = dr[0].ToString();
            }

        }
        private void yasOrtalama()
        {
            SqlCommand ortalama = new SqlCommand("select AVG(hYas) from tbl_HastaBilgi", bgl.baglan());
            IDataReader dr = ortalama.ExecuteReader();
            while (dr.Read())
            {
                lblYasOrtalama.Text = dr[0].ToString();
            }

        }
        private void erkekSayi()
        {
            SqlCommand erkekSayi = new SqlCommand("select COUNT(*) from tbl_HastaBilgi where hCinsiyet = 'Erkek'", bgl.baglan());
            IDataReader dr = erkekSayi.ExecuteReader();
            while (dr.Read())
            {
                lblErkekSayi.Text = dr[0].ToString();
            }

        }
        private void kadinSayi()
        {
            SqlCommand kadinSayi = new SqlCommand("select COUNT(*) from tbl_HastaBilgi where hCinsiyet = 'Kadın'", bgl.baglan());
            IDataReader dr = kadinSayi.ExecuteReader();
            while (dr.Read())
            {
                lblKadinSayi.Text = dr[0].ToString();
            }
        }
        private void toplamExSayisi()
        {
            SqlCommand toplamExSayisi = new SqlCommand("select COUNT(*) from tbl_HastaBilgi where hExMi = 1", bgl.baglan());
            IDataReader dr = toplamExSayisi.ExecuteReader();
            while (dr.Read())
            {
                lblExSayi.Text = dr[0].ToString();
            }
        }
    }
}
