using ChampionsCompanion.App.UserControls;
using ChampionsCompanion.Core.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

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
            mazo = new Deck();
            mazo_aux = CopiarDeck(mazo);

            InitializeComponent();
        }

        public NewDeck(Deck edmazo)
        {
            mazo = edmazo;
            mazo_aux = CopiarDeck(edmazo);

            InitializeComponent();
        }

        public Deck MazoActual
        {
            get { return mazo_aux; }
        }

        private Deck CopiarDeck(Deck original)
        {
            Deck copia = new Deck
            {
                Id = original.Id,
                Name = original.Name,
                HeroId = original.HeroId,
                Hero = original.Hero,
                AspectId = original.AspectId,
                Aspect = original.Aspect,
                ImagePath = original.ImagePath,
                DateCreation = original.DateCreation,
                DateUpdate = original.DateUpdate
            };

            foreach (DeckSlot slot in original.Slots)
            {
                copia.Slots.Add(new DeckSlot
                {
                    Deck = copia,
                    DeckId = copia.Id,
                    Card = slot.Card,
                    CardId = slot.CardId,
                    Quantity = slot.Quantity
                });
            }

            return copia;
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
            hero.Name = "None";
            hero.Id = -1;

            heros.Add(hero);
            cbHero.ItemsSource = heros;

            if(mazo_aux.Hero != null)
            {
                cbHero.SelectedItem = mazo_aux.Hero;

            }
            else
            {
                cbHero.SelectedItem = hero;
            }


            List<string> costos = new List<string>();
            costos.Add("---");

            for (int i = 0; i < 10; i++)
            {
                costos.Add("" + i);
            }

            cbCost.ItemsSource = costos;
            cbCost.SelectedItem = "---";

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

            rbJustice.IsChecked = false;
            rbAggression.IsChecked = false;
            rbProtection.IsChecked = false;
            rbLeadership.IsChecked = false;

            switch (mazo_aux.AspectId)
            {
                case 3: rbJustice.IsChecked = true; break;
                case 4: rbAggression.IsChecked = true; break;
                case 5: rbProtection.IsChecked = true; break;
                case 6: rbLeadership.IsChecked = true; break;
            }

            lstHeroCards.ItemsSource = hero_card;
            lstDeckAllies.ItemsSource = ally_card;
            lstDeckEvents.ItemsSource = event_card;
            lstDeckUpgrades.ItemsSource = upgrade_card;
            lstDeckOthers.ItemsSource = support_card;

            RefrescarListas();
            UpdateProgress();
        }

        private void UpdateProgress()
        {
            lbDeckProgress.Content = "" + mazo_aux.CardCount;
            pbDeckProgress.Value = mazo_aux.CardCount;
            lbCardCount.Content = mazo_aux.CardCount + " cards";

            if (mazo_aux.IsCardCountValid)
            {
                pbDeckProgress.Background = (System.Windows.Media.Brush)FindResource("StatusOkBackground");
                pbDeckProgress.Foreground = (System.Windows.Media.Brush)FindResource("StatusOkForeground");

                bdProgres.Background = (System.Windows.Media.Brush)FindResource("StatusOkBackground");

                bdDeckStatus.Background = (System.Windows.Media.Brush)FindResource("StatusOkBackground");
                lbDeckStatus.Foreground = (System.Windows.Media.Brush)FindResource("StatusOkForeground");
                lbDeckStatus.Content = "Complete";

                lbDeckValidation.Content = "S2: Valid deck";
                
            }
            else
            {
                pbDeckProgress.Background = (System.Windows.Media.Brush)FindResource("StatusBadBackground");
                pbDeckProgress.Foreground = (System.Windows.Media.Brush)FindResource("StatusBadForeground");

                bdProgres.Background = (System.Windows.Media.Brush)FindResource("StatusBadBackground");

                bdDeckStatus.Background = (System.Windows.Media.Brush)FindResource("StatusBadBackground");
                lbDeckStatus.Foreground = (System.Windows.Media.Brush)FindResource("StatusBadForeground");
                lbDeckStatus.Content = "Incomplete";

                if (mazo_aux.CardCount < 40)
                {
                    lbDeckValidation.Content = "S2: " + mazo_aux.CardCount + " cards. Add at least " + (40 - mazo_aux.CardCount) + " more.";
                }
                else
                {
                    lbDeckValidation.Content = "S2: " + mazo_aux.CardCount + " cards. Remove at least " + (mazo_aux.CardCount - 50) + " more.";
                }
                
            }
        }

        private void DeckCardListItem_AddRequested(object sender, EventArgs e)
        {
            if (sender is DeckCardListItem control)
            {
                Card carta = control.DataContext as Card;

                if (carta == null)
                    return;

                DeckSlot slot = mazo_aux.Slots.FirstOrDefault(s => s.CardId == carta.Id);

                if (slot != null && slot.Quantity < carta.Quantity)
                {
                    slot.Quantity++;
                }

                control.RefrescarCartes();

                RefrescarListas();
                UpdateProgress();
            }
        }

        private void DeckCardListItem_RemoveRequested(object sender, EventArgs e)
        {
            if (sender is DeckCardListItem control)
            {
                Card carta = control.DataContext as Card;

                if (carta == null)
                    return;

                DeckSlot slot = mazo_aux.Slots.FirstOrDefault(s => s.CardId == carta.Id);

                if (slot != null)
                {
                    if (slot.Quantity > 1)
                    {
                        slot.Quantity--;
                    }
                    else
                    {
                        mazo_aux.Slots.Remove(slot);
                    }
                }

                control.RefrescarCartes();

                RefrescarListas();
                UpdateProgress();
            }
        }

        private void CardListItem_AddRequested(object sender, EventArgs e)
        {
            if (sender is CardListItem control)
            {
                Card carta = control.DataContext as Card;

                if (carta == null)
                    return;

                DeckSlot slot = mazo_aux.Slots.FirstOrDefault(s => s.CardId == carta.Id);

                if (slot == null)
                {
                    mazo_aux.Slots.Add(new DeckSlot
                    {
                        Deck = mazo_aux,
                        DeckId = mazo_aux.Id,
                        Card = carta,
                        CardId = carta.Id,
                        Quantity = 1
                    });
                }
                else
                {
                    if (slot.Quantity < carta.Quantity)
                        slot.Quantity++;
                }

                control.RefrescarCartes();

                RefrescarListas();
                UpdateProgress();
            }
        }

        private void RefrescarListas()
        {
            hero_card.Clear();
            ally_card.Clear();
            event_card.Clear();
            resource_card.Clear();
            support_card.Clear();
            upgrade_card.Clear();

            foreach (DeckSlot d in mazo_aux.Slots)
            {
                if (d.Card == null)
                    continue;

                if (d.Card.Hero == mazo_aux.Hero)
                {
                    hero_card.Add(d.Card);
                }
                else
                {
                    switch (d.Card.TypeId)
                    {
                        case 1:
                            ally_card.Add(d.Card);
                            break;

                        case 2:
                            event_card.Add(d.Card);
                            break;

                        case 3:
                            resource_card.Add(d.Card);
                            break;

                        case 4:
                            support_card.Add(d.Card);
                            break;

                        case 5:
                            upgrade_card.Add(d.Card);
                            break;
                    }
                }
            }

            lstHeroCards.Items.Refresh();
            lstDeckAllies.Items.Refresh();
            lstDeckEvents.Items.Refresh();
            lstDeckUpgrades.Items.Refresh();
            lstDeckOthers.Items.Refresh();
            lstAvailableCards.Items.Refresh();
        }

        private void btCancel_Click(object sender, RoutedEventArgs e)
        {
            // Restaurar los datos originales sin cambiar la instancia de mazo_aux
            mazo_aux.Name = mazo.Name;
            mazo_aux.Hero = mazo.Hero;
            mazo_aux.HeroId = mazo.HeroId;
            mazo_aux.Aspect = mazo.Aspect;
            mazo_aux.AspectId = mazo.AspectId;
            mazo_aux.ImagePath = mazo.ImagePath;
            mazo_aux.DateCreation = mazo.DateCreation;
            mazo_aux.DateUpdate = mazo.DateUpdate;

            mazo_aux.Slots.Clear();

            foreach (DeckSlot slot in mazo.Slots)
            {
                mazo_aux.Slots.Add(new DeckSlot
                {
                    Deck = mazo_aux,
                    DeckId = mazo_aux.Id,
                    Card = slot.Card,
                    CardId = slot.CardId,
                    Quantity = slot.Quantity
                });
            }

            txtDeckName.Text = mazo_aux.Name;

            if (mazo_aux.Hero != null)
            {
                cbHero.SelectedItem = mazo_aux.Hero;
            }
            else
            {
                cbHero.SelectedIndex = 0;
            }

            rbJustice.IsChecked = false;
            rbAggression.IsChecked = false;
            rbProtection.IsChecked = false;
            rbLeadership.IsChecked = false;

            switch (mazo_aux.AspectId)
            {
                case 3: rbJustice.IsChecked = true; break;
                case 4: rbAggression.IsChecked = true; break;
                case 5: rbProtection.IsChecked = true; break;
                case 6: rbLeadership.IsChecked = true; break;
                default: rbJustice.IsChecked = true; break;
            }

            RefrescarListas();
            filtrarCartes();
            UpdateProgress();
        }

        private void btSave_Click(object sender, RoutedEventArgs e)
        {
            bool correcte = true;

            if (string.IsNullOrWhiteSpace(txtDeckName.Text))
            {
                txtDeckName.BorderBrush = System.Windows.Media.Brushes.IndianRed;
                correcte = false;
            }
            else
            {
                mazo_aux.Name = txtDeckName.Text;
                txtDeckName.BorderBrush = System.Windows.Media.Brushes.Gray;
            }


            if (mazo_aux.HeroId == -1)
            {
                cbHero.BorderBrush = System.Windows.Media.Brushes.IndianRed;
                correcte = false;
            }
            else
            {
                cbHero.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            

            if (rbJustice.IsChecked == true)
                mazo_aux.AspectId = 3;
            else if (rbAggression.IsChecked == true)
                mazo_aux.AspectId = 4;
            else if (rbProtection.IsChecked == true)
                mazo_aux.AspectId = 5;
            else if (rbLeadership.IsChecked == true)
                mazo_aux.AspectId = 6;
            else
                correcte = false;

            if (correcte)
            {
                mazo_aux.DateUpdate = DateTime.Now;

                if (mazo.Id == 0)
                {
                    mazo_aux.DateCreation = DateTime.Now;
                    AppServices.Decks.Add(mazo_aux);
                }
                else
                {
                    AppServices.Decks.Update(mazo_aux);
                }

                NavigationService.Navigate(new DecksPage());
            }
        }

        private void rbAspect_Click(object sender, RoutedEventArgs e)
        {
            rbJustice.IsChecked = false;
            rbAggression.IsChecked = false;
            rbProtection.IsChecked = false;
            rbLeadership.IsChecked = false;
            if (sender == rbJustice)
            {
                rbJustice.IsChecked = true;

            }
            else if (sender == rbAggression)
            {
                rbAggression.IsChecked = true;
            }
            else if (sender == rbProtection)
            {
                rbProtection.IsChecked = true;
            }
            else if (sender == rbLeadership)
            {
                rbLeadership.IsChecked = true;

            }
            filtrarCartes();
        }

        private void filtrarCartes()
        {
            int aspecte = -1;

            if (rbJustice.IsChecked == true)
                aspecte = 3;
            else if (rbAggression.IsChecked == true)
                aspecte = 4;
            else if (rbProtection.IsChecked == true)
                aspecte = 5;
            else if (rbLeadership.IsChecked == true)
                aspecte = 6;

            int tipus = (cbType.SelectedItem as CardType).Id;
            string cost = cbCost.SelectedItem as string;

            cards = AppServices.Cards.GetAllFiltrats(txtSearch.Text, aspecte, tipus, -1, -1, cost);
            cards.AddRange(AppServices.Cards.GetAllFiltrats(txtSearch.Text, 2, tipus, -1, -1, cost));

            lstAvailableCards.ItemsSource = cards;
        }

        private void cbFiltre_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbType.IsLoaded && cbType.HasItems && cbType.SelectedItem != null &&
                cbCost.IsLoaded && cbCost.HasItems && cbCost.SelectedItem != null)
            {
                filtrarCartes();
            }
        }

        private void txtSearch_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                filtrarCartes();
            }
        }

        private void cbHero_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbHero.IsLoaded && cbHero.HasItems && cbHero.SelectedItem != null)
            {
                Hero heroAnterior = mazo_aux.Hero;
                Hero hero = cbHero.SelectedItem as Hero;

                mazo_aux.Hero = hero;
                mazo_aux.HeroId = hero.Id;

                foreach (DeckSlot slot in mazo_aux.Slots.ToList())
                {
                    if (slot.Card.Hero == heroAnterior || slot.Card.Hero == hero)
                    {
                        mazo_aux.Slots.Remove(slot);
                    }
                }

                hero_card.Clear();

                if (hero.Id != -1)
                {
                    List<Card> cartes_herois = AppServices.Cards.GetAllFiltrats("", -1, -1, hero.Id, -1, "---");

                    foreach (Card cart in cartes_herois)
                    {
                        mazo_aux.Slots.Add(new DeckSlot
                        {
                            Deck = mazo_aux,
                            DeckId = mazo_aux.Id,
                            Card = cart,
                            CardId = cart.Id,
                            Quantity = cart.Quantity
                        });

                        hero_card.Add(cart);
                    }
                }

                lstHeroCards.Items.Refresh();
                UpdateProgress();
            }
        }

        private void btReturn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new DecksPage());
        }
    }
}