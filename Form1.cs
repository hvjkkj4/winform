using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Xml.Linq;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        // 内存集合，存放所有人员数据
        private readonly List<Person> personList = new List<Person>();

        public Form1()
        {
            InitializeComponent();
            // 窗体加载时初始化表格列
            InitDataGridView();
        }

        /// <summary>
        /// 初始化DataGridView表格列：选择框、姓名、年龄、性别、删除按钮
        /// </summary>
        private void InitDataGridView()
        {
            // 复选框选择列
            DataGridViewCheckBoxColumn colCheck = new DataGridViewCheckBoxColumn();
            colCheck.Name = "colCheck";
            colCheck.HeaderText = "选择";
            colCheck.Width = 60;
            dgvData.Columns.Add(colCheck);

            dgvData.Columns.Add("colName", "姓名");
            dgvData.Columns["colName"].Width = 120;

            dgvData.Columns.Add("colAge", "年龄");
            dgvData.Columns["colAge"].Width = 80;

            dgvData.Columns.Add("colSex", "性别");
            dgvData.Columns["colSex"].Width = 80;

            // 删除按钮列，宽度缩小
            DataGridViewButtonColumn colDelete = new DataGridViewButtonColumn();
            colDelete.Name = "colDel";
            colDelete.HeaderText = "删除";
            colDelete.Text = "删除";
            colDelete.UseColumnTextForButtonValue = true;
            colDelete.Width = 80;
            dgvData.Columns.Add(colDelete);

            // 全部文字居中
            dgvData.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvData.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // 关闭底部空白新增行
            dgvData.AllowUserToAddRows = false;
        }

        /// <summary>
        /// 刷新表格数据
        /// </summary>
        private void RefreshGrid()
        {
            dgvData.Rows.Clear();
            foreach (var item in personList)
            {
                int row = dgvData.Rows.Add();
                DataGridViewRow r = dgvData.Rows[row];
                r.Cells["colName"].Value = item.Name;
                r.Cells["colAge"].Value = item.Age;
                r.Cells["colSex"].Value = item.Sex;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// 添加按钮点击事件
        /// </summary>
        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string sex = txtSex.Text.Trim();
            int age;

            // 1.空值校验
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(sex))
            {
                MessageBox.Show("姓名、性别不能为空！");
                return;
            }
            // 2.年龄数字校验
            if (!int.TryParse(txtAge.Text, out age) || age <= 0)
            {
                MessageBox.Show("年龄必须填写正整数！");
                return;
            }
            // 3.性别限制：只允许男、女
            if (sex != "男" && sex != "女")
            {
                MessageBox.Show("性别只能输入「男」或「女」，请重新填写！");
                txtSex.Clear();
                txtSex.Focus(); // 光标定位到性别输入框
                return;
            }

            // 校验全部通过，存入集合
            personList.Add(new Person(name, age, sex));
            RefreshGrid();

            // 清空输入框
            txtName.Clear();
            txtAge.Clear();
            txtSex.Clear();
        }

        /// <summary>
        /// 表格单元格点击，处理删除按钮
        /// </summary>
        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // 跳过表头
            if (e.RowIndex < 0)
                return;
            // 无数据直接退出
            if (personList.Count == 0)
                return;
            // 只响应删除按钮列
            if (e.ColumnIndex != dgvData.Columns["colDel"].Index)
                return;

            int targetIndex = e.RowIndex;
            if (targetIndex >= personList.Count)
                return;

            personList.RemoveAt(targetIndex);
            RefreshGrid();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtSex_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

