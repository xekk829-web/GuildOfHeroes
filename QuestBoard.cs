public class QuestBoard {
    private readonly Guild _guild;
    private readonly List<Quest> _quests = new List<Quest>();

    public QuestBoard(Guild guild) {
        _guild = guild;
    }

    public bool AddQuest(Quest quest) {
        if (FindQuest(quest.Id) != null) {
            return false;
        }

        if (quest.Status != QuestStatus.Open) {
            return false;
        }

        _quests.Add(quest);
        return true;
    }

    public Quest? FindQuest(int questId) {
        foreach (Quest quest in _quests) {
            if (quest.Id == questId) {
                return quest;
            }
        }
        return null;
    }

    public bool IsAssigned(Hero hero) {
        foreach (Quest quest in _quests) {
            if (quest.Status == QuestStatus.Assigned && quest.AssignedHero == hero) {
                return true;
            }
        }
        return false;
    }

    public bool TryAssign(int questId, string heroName) {
        Quest? quest = FindQuest(questId);
        if (quest == null) {
            return false;
        }

        Hero? hero = _guild.FindHeroByName(heroName);
        if (hero == null) {
            return false;
        }

        if (IsAssigned(hero)) {
            return false;
        }

        return quest.TryAssign(hero);
    }

    public bool TryComplete(int questId) {
        Quest? quest = FindQuest(questId);
        if (quest == null) {
            return false;
        }
        return quest.TryComplete();
    }

    public bool TryCancel(int questId) {
        Quest? quest = FindQuest(questId);
        if (quest == null) {
            return false;
        }
        return quest.TryCancel();
    }

    public bool TryRemoveMember(string heroName) {
        Hero? hero = _guild.FindHeroByName(heroName);
        if (hero == null) {
            return false;
        }

        foreach (Quest quest in _quests) {
            if (quest.AssignedHero == hero) {
                return false;
            }
        }

        return _guild.RemoveHero(hero.Name);
    }

    public List<Quest> GetQuests() {
        return new List<Quest>(_quests);
    }

    public int CountByStatus(QuestStatus status) {
        int counter = 0;

        foreach (Quest quest in _quests) {
            if (quest.Status == status) {
                counter++;
            }
        }

        return counter;
    }

    public Quest? FindActiveQuest(string heroName) {
        Hero? hero = _guild.FindHeroByName(heroName);

        if (hero == null) {
            return null;
        }

        foreach (Quest quest in _quests) {
            if (quest.Status == QuestStatus.Assigned && quest.AssignedHero == hero) {
                return quest;
            }
        }

        return null;
    }

    public List<Quest> GetQuestsOf(string heroName) {
        List<Quest> herosQuests = new List<Quest>();

        Hero? hero = _guild.FindHeroByName(heroName);
        if (hero == null) {
            return herosQuests;
        }

        foreach (Quest quest in _quests) {
            if (quest.AssignedHero == hero) {
                herosQuests.Add(quest);
            }
        }

        return herosQuests;
    }
}
