using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using CMCSPrototypeWPF.Models;
using CMCSPrototypeWPF.Services;

namespace CMCSPrototypeWPF
{
    public partial class NewClaimWindow : Window
    {
        private readonly ClaimService _service;
        private readonly User _lecturer;
        private readonly ObservableCollection<ClaimItem> _items = new();
        private readonly List<string> _docs = new();

        public NewClaimWindow(ClaimService service, User lecturer)
        {
            InitializeComponent();
            _service = service;
            _lecturer = lecturer;

            // starter rows (optional)
            _items.Add(new ClaimItem { Description = "Lecture: Advanced Topics", Hours = 2, HourlyRate = 120 });
            _items.Add(new ClaimItem { Description = "Tutorial: Lab", Hours = 2, HourlyRate = 100 });
            ItemsGrid.ItemsSource = _items;
        }

        private void AddFile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dlg = new OpenFileDialog
                {
                    Title = "Select supporting document",
                    Filter = "Allowed Files|*.pdf;*.docx;*.xlsx",
                    Multiselect = true
                };
                if (dlg.ShowDialog() == true)
                {
                    foreach (var f in dlg.FileNames)
                    {
                        // validate early (size/type)
                        _service.ValidateFile(f);
                        _docs.Add(f);
                        FilesList.Items.Add(System.IO.Path.GetFileName(f));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "File Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var month = MonthBox.Text?.Trim();
                if (string.IsNullOrWhiteSpace(month))
                {
                    MessageBox.Show("Please enter claim month (YYYY-MM).", "Validation", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var claim = _service.SubmitClaim(_lecturer, month, _items, _docs);
                MessageBox.Show($"Claim #{claim.ClaimId} submitted.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Submit Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}
