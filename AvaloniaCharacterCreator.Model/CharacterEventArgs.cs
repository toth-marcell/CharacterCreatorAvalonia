namespace CharacterCreatorAvalonia.Model
{
    public class CharacterEventArgs : EventArgs
    {
        public int Strength { get; private set; }
        public int Dexterity { get; private set; }
        public int Constitution { get; private set; }
        public int Intelligence { get; private set; }
        public int Wisdom { get; private set; }
        public int Charisma { get; private set; }
        public string CharImage { get; private set; }
        public CharacterEventArgs(int strength, int dexterity, int constitution, int intelligence, int wisdom, int charisma, string charImage)
        {
            Strength = strength;
            Dexterity = dexterity;
            Constitution = constitution;
            Intelligence = intelligence;
            Wisdom = wisdom;
            Charisma = charisma;
            CharImage = charImage;
        }
    }
}
