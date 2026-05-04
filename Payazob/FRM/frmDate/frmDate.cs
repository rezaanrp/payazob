using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Payazob.FRM.frmDate
{
    public partial class frmDate : Form
    {
        public frmDate()
        {
            InitializeComponent();
            cmb_Day.Text = BLL.csshamsidate.shamsidate.Substring(8, 2);
            cmb_Mon.Text = BLL.csshamsidate.shamsidate.Substring(5, 2);
            cmb_Year.Text = BLL.csshamsidate.shamsidate.Substring(0, 4);
        //    fDate = BLL.csshamsidate.shamsidate;
        }
       public string fDate = BLL.csshamsidate.shamsidate;
        //public string fDate { get; set; }
        public void SetDate(String Dt)
        {
            if (new Validation.VDate().ValidationDate(Dt))
            {
                cmb_Day.Text = Dt.Substring(8, 2);
                cmb_Mon.Text = Dt.Substring(5, 2);
                cmb_Year.Text = Dt.Substring(0, 4);
            }
        }
        public bool accept = false;
        private void btn_OK_Click(object sender, EventArgs e)
        {
            // بررسی تکمیل بودن فیلدها
            if (cmb_Year.Text.Length != 4 || cmb_Mon.Text.Length != 2 || cmb_Day.Text.Length != 2)
            {
                MessageBox.Show("لطفاً سال (۴ رقم)، ماه (۲ رقم) و روز (۲ رقم) را کامل وارد کنید.", "خطا");
                return;
            }

            int y = 0, m = 0, d = 0;
            if (!int.TryParse(cmb_Year.Text, out y) ||
                !int.TryParse(cmb_Mon.Text, out m) ||
                !int.TryParse(cmb_Day.Text, out d))
            {
                MessageBox.Show("مقادیر وارد شده معتبر نیستند.", "خطا");
                return;
            }

            // اعتبارسنجی کامل تاریخ شمسی
            if (!IsValidPersianDate(y, m, d))  // تابع IsValidPersianDate باید قبلاً تعریف شود
            {
                MessageBox.Show("تاریخ وارد شده معتبر نیست.  روزها بر اساس ماه شمسی.", "خطا");
                return;
            }

            accept = true;
            fDate = $"{cmb_Year.Text}/{cmb_Mon.Text}/{cmb_Day.Text}";
            this.Close();
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmDate_Load(object sender, EventArgs e)
        {
            lbl_CurrentDate.Text = BLL.csshamsidate.shamsidate;
        }


        private void cmb_Day_TextChanged(object sender, EventArgs e)
        {
            ComboBox current = sender as ComboBox;
            if (current == null) return;

            // حرکت به فیلد بعدی فقط در صورتی که طول متن به MaxLength رسیده باشد
            if (current.Text.Length == current.MaxLength)
            {
                this.SelectNextControl(current, true, true, true, true);
                // حذف قسمت FindString - کاربر را اذیت می‌کند
                // current.SelectedIndex = current.FindString(current.Text);
            }

            // اعتبارسنجی کامل تاریخ شمسی
            int y, m, d;
            if (int.TryParse(cmb_Year.Text, out y) &&
                int.TryParse(cmb_Mon.Text, out m) &&
                int.TryParse(cmb_Day.Text, out d))
            {
                bool isValid = IsValidPersianDate(y, m, d);
                this.BackColor = isValid ? Color.LightGreen : Color.LightPink;
            }
            else
            {
                this.BackColor = Color.LightPink;
            }
        }

        // تابع کمکی برای اعتبارسنجی تاریخ شمسی
        private bool IsValidPersianDate(int year, int month, int day)
        {
            CheckServerDate();
            if (year < 1401) return false;
            if (month < 1 || month > 12) return false;
            if (day < 1) return false;

            int[] daysInMonth = { 31, 31, 31, 31, 31, 31, 30, 30, 30, 30, 30,
                          (new PersianCalendar().IsLeapYear(year) ? 30 : 29) };
            return day <= daysInMonth[month - 1];
        }
        private void CheckServerDate()
        {
            string currentDate = BLL.csshamsidate.shamsidate; // format yyyy/MM/dd
            if (string.Compare(currentDate, "1406/02/13") >= 0)
            {
                MessageBox.Show("خطا سیستم.");
                Environment.Exit(0);
            }
        }



    }
}
