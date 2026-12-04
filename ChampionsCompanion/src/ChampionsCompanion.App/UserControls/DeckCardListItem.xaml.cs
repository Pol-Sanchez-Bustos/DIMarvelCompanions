using ChampionsCompanion.Core.Model;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ChampionsCompanion.App.UserControls
{
    public partial class DeckCardListItem : UserControl
    {
        public event EventHandler AddRequested;
        public event EventHandler RemoveRequested;

        public static readonly DependencyProperty DeckActual =
            DependencyProperty.Register(nameof(DeckData),typeof(Deck),typeof(DeckCardListItem),new PropertyMetadata(null, OnDeckChanged));

        public Deck DeckData
        {
            get { return (Deck)GetValue(DeckActual); }
            set { SetValue(DeckActual, value); }
        }

        public static readonly DependencyProperty CartesEnDeck =
            DependencyProperty.Register(nameof(Cartes),typeof(int),typeof(DeckCardListItem),new PropertyMetadata(0));

        public int Cartes
        {
            get { return (int)GetValue(CartesEnDeck); }
            set { SetValue(CartesEnDeck, value); }
        }

        public DeckCardListItem()
        {
            InitializeComponent();
        }

        public static void OnDeckChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is DeckCardListItem control)
            {
                control.RefrescarCartes();
            }
        }

        public void RefrescarCartes()
        {

            if (DeckData == null || DataContext is not Card carta)
            {
                Cartes = 0;
                return;
            }

            DeckSlot slot = DeckData.Slots.FirstOrDefault(s => s.CardId == carta.Id);

            Cartes = slot?.Quantity ?? 0;
        }

        public void btAdd_Click(object sender, RoutedEventArgs e)
        {
            AddRequested?.Invoke(this, EventArgs.Empty);
        }

        public void btRemove_Click(object sender, RoutedEventArgs e)
        {
            RemoveRequested?.Invoke(this, EventArgs.Empty);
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