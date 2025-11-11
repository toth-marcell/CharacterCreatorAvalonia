using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CharacterCreatorAvalonia.Model;
using CommunityToolkit.Mvvm.Input;

namespace CharacterCreatorAvalonia.ViewModels
{
    internal class CharacterViewModel : ViewModelBase
    {
        CharacterModel Model;

        int strength;
        public int Strength { get => strength; set { if (strength != value) { strength = value; OnPropertyChanged(nameof(Strength)); Model.SetStrength(value); } } }

        int dexterity;
        public int Dexterity { get => dexterity; set { if (dexterity != value) { dexterity = value; OnPropertyChanged(nameof(Dexterity)); Model.SetDexterity(value); } } }

        int constitution;
        public int Constitution { get => constitution; set { if (constitution != value) { constitution = value; OnPropertyChanged(nameof(Constitution)); Model.SetConstitution(value); } } }

        int intelligence;
        public int Intelligence { get => intelligence; set { if (intelligence != value) { intelligence = value; OnPropertyChanged(nameof(Intelligence)); Model.SetIntelligence(value); } } }

        int wisdom;
        public int Wisdom { get => wisdom; set { if (wisdom != value) { wisdom = value; OnPropertyChanged(nameof(Wisdom)); Model.SetWisdom(value); } } }

        int charisma;
        public int Charisma { get => charisma; set { if (charisma != value) { charisma = value; OnPropertyChanged(nameof(Charisma)); Model.SetCharisma(value); } } }

        public RelayCommand NewRandomCharCommand { get; private set; }
        public RelayCommand<string> ChangeCharImageCommand { get; private set; }

        string charImage = "avares://CharacterCreatorAvalonia/Assets/character1.webp";
        public string CharImage { get => charImage; set { if (charImage != value) { charImage = value; OnPropertyChanged(); OnPropertyChanged(nameof(CharImageBitmap)); Model.SetCharImage(value); } } }
        public Bitmap CharImageBitmap => new(AssetLoader.Open(new System.Uri(CharImage)));

        public CharacterViewModel(CharacterModel model)
        {
            Model = model;
            Model.CharacterChanged += Model_CharacterChanged;
            NewRandomCharCommand = new RelayCommand(Model.CreateRandomCharacter);
            ChangeCharImageCommand = new RelayCommand<string>(ChangeCharImage);
        }

        private void Model_CharacterChanged(object sender, CharacterEventArgs e)
        {
            Strength = e.Strength;
            Dexterity = e.Dexterity;
            Constitution = e.Constitution;
            Intelligence = e.Intelligence;
            Wisdom = e.Wisdom;
            Charisma = e.Charisma;
            CharImage = e.CharImage;
        }

        void ChangeCharImage(string number)
        {
            CharImage = $"avares://CharacterCreatorAvalonia/Assets/character{number}.webp";
        }

        public CharacterViewModel() { }
    }
}
