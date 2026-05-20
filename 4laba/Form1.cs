using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WarehouseApp;

namespace _4laba
{
    public partial class Form1 : Form
    {
        private List<StockItem> items = new List<StockItem>();
        private List<StockItem> filteredItems = new List<StockItem>();
        private bool deficitMode = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbCategory.Items.Add("Еда");
            cmbCategory.Items.Add("Техника");
            cmbCategory.Items.Add("Одежда");
            cmbCategory.SelectedIndex = 0;
        }

        private void UpdateListBox()
        {
            lstItems.Items.Clear();
            foreach (var item in filteredItems)
            {
                lstItems.Items.Add($"{item.Name} | {item.Category} | {item.Quantity} шт.");
            }
            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            int total = 0;
            foreach (var item in filteredItems)
            {
                total += item.Quantity;
            }
            lblTotalItems.Text = $"Всего товаров: {total} шт.";

            bool hasDeficit = filteredItems.Any(item => item.Quantity < 5);
            if (hasDeficit)
            {
                lblDeficitWarning.Text = "СРОЧНО ТРЕБУЕТСЯ ЗАКУПКА!";
                lblDeficitWarning.ForeColor = Color.White;
                lblDeficitWarning.Font = new Font(lblDeficitWarning.Font, FontStyle.Bold);
            }
            else
            {
                lblDeficitWarning.Text = "";
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string search = txtSearch.Text.ToLower();

            if (deficitMode)
            {
                filteredItems = items.Where(item => item.Quantity < 3).ToList();
            }
            else
            {
                filteredItems = items.ToList();
            }

            if (!string.IsNullOrEmpty(search))
            {
                filteredItems = filteredItems.Where(item => item.Name.ToLower().Contains(search)).ToList();
            }

            UpdateListBox();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название товара!", "Ошибка");
                return;
            }

            int quantity = (int)numQuantity.Value;
            string category = cmbCategory.SelectedItem.ToString();

            StockItem newItem = new StockItem
            {
                Name = name,
                Quantity = quantity,
                Category = category
            };

            items.Add(newItem);
            ApplyFilter();

            txtName.Clear();
            numQuantity.Value = 0;
        }

        private void btnIncrease_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите товар!", "Ошибка");
                return;
            }

            StockItem selected = filteredItems[lstItems.SelectedIndex];
            StockItem original = items.First(i => i.Name == selected.Name && i.Category == selected.Category);
            original.Quantity++;

            ApplyFilter();

            for (int i = 0; i < filteredItems.Count; i++)
            {
                if (filteredItems[i].Name == original.Name && filteredItems[i].Category == original.Category)
                {
                    lstItems.SelectedIndex = i;
                    break;
                }
            }
        }

        private void btnDecrease_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите товар!", "Ошибка");
                return;
            }

            StockItem selected = filteredItems[lstItems.SelectedIndex];
            StockItem original = items.First(i => i.Name == selected.Name && i.Category == selected.Category);

            if (original.Quantity > 0)
            {
                original.Quantity--;
                ApplyFilter();

                for (int i = 0; i < filteredItems.Count; i++)
                {
                    if (filteredItems[i].Name == original.Name && filteredItems[i].Category == original.Category)
                    {
                        lstItems.SelectedIndex = i;
                        break;
                    }
                }
            }
            else
            {
                MessageBox.Show("Количество не может быть меньше 0!", "Ошибка");
            }
        }

        private void btnShowDeficit_Click(object sender, EventArgs e)
        {
            deficitMode = true;
            ApplyFilter();
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            deficitMode = false;
            ApplyFilter();
        }
    }
}
