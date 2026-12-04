
using ChampionsCompanion.App.UserControls;
using ChampionsCompanion.Core.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace ChampionsCompanion.App.Pages
{
    public partial class NewDeck : Page
    {
        List<Card> cards;
        List<Card> cards_filter;
        ObservableCollection<Card> hero_card = new ObservableCollection<Card>();
        ObservableCollection<Card> ally_card = new ObservableCollection<Card>();
        ObservableCollection<Card> event_card = new ObservableCollection<Card>();
        ObservableCollection<Card> resource_card = new ObservableCollection<Card>();
        ObservableCollection<Card> support_card = new ObservableCollection<Card>();
        ObservableCollection<Card> upgrade_card = new ObservableCollection<Card>();
        Deck mazo, mazo_aux;

        public NewDeck()
        {
            InitializeComponent();
        }

        public NewDeck(Deck edmazo)
        {
            mazo = edmazo;
            mazo_aux = edmazo;
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {

            List<CardType> types = AppServices.CardTypes.getAll();

            CardType typ = new CardType();
            typ.Name = "All";
            typ.Id = -1;

            types.Add(typ);
            cbType.ItemsSource = types;
            cbType.SelectedItem = typ;

            List<Hero> heros = AppServices.Heros.getAll();

            Hero hero = new Hero();
            hero.Name = "All";
            hero.Id = -1;

            heros.Add(hero);
            cbHero.ItemsSource = heros;
            cbHero.SelectedItem = hero;
            cbHero.IsEnabled = false;

            List<String> costos = new List<String>();
            costos.Add("---");

            for (int i = 0; i < 10; i++)
            {
                costos.Add("" + i);
            }

            cbCost.ItemsSource = costos;
            cbCost.SelectedItem = "---";

            if (mazo_aux == null)
            {
                mazo_aux = new Deck();
                
            }
            else
            {
                txtDeckName.Text = mazo_aux.Name;
                cbHero.SelectedItem = mazo_aux.Hero;

                int aspecte = -1;

                if (mazo_aux.AspectId != null)
                {
                    aspecte = (int)mazo_aux.AspectId;
                }

                cards = AppServices.Cards.GetAllFiltrats("", aspecte, -1, -1, -1, "---");
                cards.AddRange(AppServices.Cards.GetAllFiltrats("", 2, -1, -1, -1, "---"));

                
                lstAvailableCards.ItemsSource = cards;

                switch (mazo.AspectId)
                {
                    case 3: rbJustice.IsEnabled = true; break;
                    case 4: rbAggression.IsEnabled = true; break;
                    case 5: rbProtection.IsEnabled = true; break;
                    case 6: rbLeadership.IsEnabled = true; break;
                }

                lbDeckProgress.Content =""+mazo.Slots.Count;
                pbDeckProgress.Value = mazo.Slots.Count;

                if(mazo.Slots.Count < 40)
                {
                    lbDeckValidation.Content = "S2: " + mazo.Slots.Count + " cards. Add at least "+(40-mazo.Slots.Count) +" more.";
                }else if( mazo.Slots.Count > 50)
                {
                    lbDeckValidation.Content = "S2: " + mazo.Slots.Count + " cards. Remove at least " + (mazo.Slots.Count - 50) + " more.";
                }
                else
                {
                    lbDeckValidation.Content = "S2: Valid deck";
                }

                foreach (DeckSlot d in mazo_aux.Slots)
                {
                    if(d.Card.Hero == mazo.Hero)
                    {
                        hero_card.Add(d.Card);
                    }
                    else
                    {
                        switch (d.Card.TypeId)
                        {
                            case 1: // Ally
                                ally_card.Add(d.Card);
                                break;

                            case 2: // Event
                                event_card.Add(d.Card);
                                break;

                            case 3: // Resource
                                resource_card.Add(d.Card);
                                break;

                            case 4: // Support
                                support_card.Add(d.Card);
                                break;

                            case 5: // Upgrade
                                upgrade_card.Add(d.Card);
                                break;
                        }
                    }
                    
                }

                lstHeroCards.ItemsSource = hero_card;
                lstDeckAllies.ItemsSource = ally_card;
                lstDeckEvents.ItemsSource = event_card;
                lstDeckUpgrades.ItemsSource = upgrade_card;
                lstDeckOthers.ItemsSource = support_card;
            }
        }

        private void DeckCardListItem_AddRequested(object sender, EventArgs e)
        {
            if (sender is DeckCardListItem control && control.DataContext is Card carta)
            {
                // Aquí tienes la carta original.
            }
        }

        private void DeckCardListItem_RemoveRequested(object sender, EventArgs e)
        {
            if (sender is DeckCardListItem control && control.DataContext is Card carta)
            {
                // Aquí tienes la carta original.
            }
        }
    }
}
