public class Guild {
    private List<Hero> _heroes = new List<Hero>();

    public string Name { get; private set; }

    public int MemberCount {
        get { return _heroes.Count; }
    }

    public Guild(string name) {
        Name = name;
    }

    public bool AddHero(Hero hero) {
        if (FindHeroByName(hero.Name) != null) {
            return false;
        }

        _heroes.Add(hero);
        return true;
    }

    public bool RemoveHero(string name) {
        Hero? hero = FindHeroByName(name);
        if (hero == null) {
            return false;
        }
        return _heroes.Remove(hero);
    }


    public Hero? FindHeroByName(string name) {
        if (string.IsNullOrWhiteSpace(name)) {
            return null;
        }

        string searchName = name.Trim();

        foreach (Hero hero in _heroes) {
            if (string.Equals(hero.Name, searchName, StringComparison.OrdinalIgnoreCase)) {
                return hero;
            }
        }

        return null;
    }


    public List<Hero> GetMembers() {
        List<Hero> result = new List<Hero>();
        foreach (Hero hero in _heroes) {
            result.Add(hero);
        }
        return result;
    }

    public int CountHealthy(int minimum) {
        int counter = 0;
        foreach (Hero hero in _heroes) {
            if (hero.Health >= minimum) {
                counter++;
            }
        }
        return counter;
    }

    public Hero? FindStrongest() {
        if (_heroes.Count == 0) {
            return null;
        }

        Hero strongest = _heroes[0];
        foreach (Hero hero in _heroes) {
            if (hero.Health > strongest.Health) {
                strongest = hero;
            }
        }

        return strongest;
    }

    public List<Hero> SelectHealthy(int minimum) {
        List<Hero> healthy = new List<Hero>();
        foreach (Hero hero in _heroes) {
            if (hero.Health >= minimum) {
                healthy.Add(hero);
            }
        }
        return healthy;
    }
}
