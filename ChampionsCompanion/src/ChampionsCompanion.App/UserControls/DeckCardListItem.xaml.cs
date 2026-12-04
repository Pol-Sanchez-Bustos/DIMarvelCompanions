using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ChampionsCompanion.App.UserControls
{
    
    public partial class DeckCardListItem : UserControl
    {
        public event EventHandler AddRequested;
        public event EventHandler RemoveRequested;

        public DeckCardListItem()
        {
            InitializeComponent();
        }

        public void btAdd_Click(object sender, RoutedEventArgs e)
        {
            AddRequested?.Invoke(this, EventArgs.Empty);
        }

        public void btRemove_Click(object sender, RoutedEventArgs e)
        {
            RemoveRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
