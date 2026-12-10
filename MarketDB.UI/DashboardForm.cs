using MarketDB.DataAccess.Context;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
namespace MarketDB.UI
{

    public partial class DashboardForm : Form
    {
        //private readonly MarketDbContext _dbContext;
        //public DashboardForm(MarketDbContext dbContext)
        //{
        //    InitializeComponent();
        //    _dbContext = dbContext;
        //}

        private readonly IDbContextFactory<MarketDbContext> _contextFactory;
        private readonly IServiceProvider _serviceProvider;
        public DashboardForm(IDbContextFactory<MarketDbContext> contextFactory, IServiceProvider serviceProvider)
        {

            InitializeComponent();
            _contextFactory = contextFactory;
            _serviceProvider = serviceProvider;
        }
        
        private void btnUrunleriListele_Click(object sender, EventArgs e)
        {

            try
            {
                using var context = _contextFactory.CreateDbContext();
                var urunler = context.Products.ToList();
                dgvUrunler.DataSource = urunler;
            }

            catch (SqlException ex)
            {
                MessageBox.Show("Database hatası: " + ex.Message);
            }

            catch (Exception ex)
            {
                MessageBox.Show("Beklenmedik hata: " + ex.Message);
            }
        }

        private void btnUrunIslemleri_Click(object sender, EventArgs e)
        {
            var frm = new frmUrunIslemleriForm(_contextFactory);
            frm.Show();
        }

        private void btnMarketIslemleri_Click(object sender, EventArgs e)
        {
            var frmMarket = new frmMarketIslemleriForm(_contextFactory);
            frmMarket.Show();
        }

        private void btnTuketiciIslemleri_Click(object sender, EventArgs e)
        {
            //var frmTuketici = new frmTuketiciIslemleriForm(_contextFactory);
            //frmTuketici.Show();
           using var frmTuketiciForm =_serviceProvider.GetRequiredService<frmTuketiciIslemleriForm>();
            frmTuketiciForm.ShowDialog();
        }

        private void btnSatisIslemleri_Click(object sender, EventArgs e)
        {
           // var frmSatis = new frmSatisIslemleriForm(_contextFactory);
           // frmSatis.ShowDialog();
            using var frmSatisForm = _serviceProvider.GetRequiredService<frmSatisIslemleriForm>();
            frmSatisForm.ShowDialog();
        }
    }
}
