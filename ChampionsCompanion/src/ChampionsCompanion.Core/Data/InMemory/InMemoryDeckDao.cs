using ChampionsCompanion.Core.Model;

namespace ChampionsCompanion.Core.Data.InMemory;

/// <summary>Phase 1 implementation of <see cref="IDeckDao"/>, over <see cref="InMemoryDataStore"/>.</summary>
public class InMemoryDeckDao : IDeckDao
{
    private readonly InMemoryDataStore _store;

    public InMemoryDeckDao() : this(InMemoryDataStore.Instance) { }

    public InMemoryDeckDao(InMemoryDataStore store) => _store = store;

    // TODO: implement the methods of IDeckDao over _store.Decks.
    public List<Deck> getAll()
    {
        return _store.Decks.ToList();
    }

    public List<Deck> GetAllFiltrats(String nom = "", int hero_id = -1, int aspect_id = -1, int compl = -1)
    {
        List<Deck> filtrats = new List<Deck>();

        foreach (Deck deck in _store.Decks.ToList())
        {
            bool comp = true;

            if (deck.Name.CompareTo(nom) != 0 && nom != "")
            {
                comp = false;
            }

            if (deck.HeroId != hero_id && hero_id != -1)
            {
                comp = false;
            }

            if (deck.AspectId != aspect_id && aspect_id != -1)
            {
                comp = false;
            }


            if (compl != 0)
            {
                if(compl == -1 && deck.IsCardCountValid)
                {
                    comp = false;
                }
                if (compl == 1 && !deck.IsCardCountValid)
                {
                    comp = false;
                }


            }



            if (comp == true)
            {
                filtrats.Add(deck);
            }

        }


        return filtrats;
    }

    public void Add(Deck deck)
    {
        if (deck == null)
            return;

        deck.Id = _store.NextDeckId();

        // Asignar IDs a las cartas del mazo
        foreach (DeckSlot slot in deck.Slots)
        {
            if (slot.Id == 0)
                slot.Id = _store.NextDeckSlotId();

            slot.Deck = deck;
            slot.DeckId = deck.Id;
        }

        _store.Decks.Add(deck);

        _store.Link();
    }

    public void Update(Deck deck)
    {
        if (deck == null)
            return;

        Deck deck_memoria = _store.Decks.FirstOrDefault(d => d.Id == deck.Id);

        if (deck_memoria == null)
            return;

        int id = deck_memoria.Id;

        // Actualizar los datos del mazo
        deck_memoria.Name = deck.Name;
        deck_memoria.HeroId = deck.HeroId;
        deck_memoria.AspectId = deck.AspectId;
        deck_memoria.ImagePath = deck.ImagePath;
        deck_memoria.DateCreation = deck.DateCreation;
        deck_memoria.DateUpdate = deck.DateUpdate;

        // Actualizar las cartas
        deck_memoria.Slots.Clear();

        foreach (DeckSlot slot in deck.Slots)
        {
            deck_memoria.Slots.Add(new DeckSlot
            {
                Id = slot.Id == 0 ? _store.NextDeckSlotId() : slot.Id,
                DeckId = id,
                Deck = deck_memoria,
                CardId = slot.CardId,
                Card = slot.Card,
                Quantity = slot.Quantity
            });
        }

        _store.Link();
    }

    public void Delete(Deck deck)
    {
        if (deck == null)
            return;

        Deck deck_memoria = _store.Decks.FirstOrDefault(d => d.Id == deck.Id);

        if (deck_memoria == null)
            return;

        _store.Decks.Remove(deck_memoria);

        _store.Link();
    }
}
