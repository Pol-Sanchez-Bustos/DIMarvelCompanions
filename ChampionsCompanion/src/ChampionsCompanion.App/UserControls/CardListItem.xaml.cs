using ChampionsCompanion.Core.Model;
using System;
using System.Drawing;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ChampionsCompanion.App.UserControls
{
    public partial class CardListItem : UserControl
    {
        public event EventHandler AddRequested;

        public static readonly DependencyProperty DeckActual =
            DependencyProperty.Register(nameof(DeckData), typeof(Deck), typeof(CardListItem), new PropertyMetadata(null, OnDeckChanged));

        public Deck DeckData
        {
            get { return (Deck)GetValue(DeckActual); }
            set { SetValue(DeckActual, value); }
        }

        public static readonly DependencyProperty CartesEnDeck =
            DependencyProperty.Register(nameof(Cartes), typeof(int), typeof(CardListItem), new PropertyMetadata(0));

        public int Cartes
        {
            get { return (int)GetValue(CartesEnDeck); }
            set { SetValue(CartesEnDeck, value); }
        }

        public CardListItem()
        {
            InitializeComponent();
        }

        public static void OnDeckChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CardListItem control)
            {
                control.RefrescarCartes();
            }
        }

        public void RefrescarCartes()
        {
            if (DeckData == null || DataContext is not Card carta)
            {
                Cartes = 0;
                Background = System.Windows.Media.Brushes.Transparent;
                return;
            }

            DeckSlot slot = DeckData.Slots.FirstOrDefault(s => s.CardId == carta.Id);

            Cartes = slot?.Quantity ?? 0;

            if (slot != null)
                Background = (System.Windows.Media.Brush)FindResource("UsedRowBrush");
            else
                Background = System.Windows.Media.Brushes.Transparent;
        }

        public void btAdd_Click(object sender, RoutedEventArgs e)
        {
            AddRequested?.Invoke(this, EventArgs.Empty);
        }

        public void UserControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            RefrescarCartes();
        }

        public void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            RefrescarCartes();
        }
    }
}