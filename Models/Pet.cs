namespace PetAdoptionSystem.Models
{
    public class Pet
    {
        public int Id { get; }
        public string Name { get; }
        public string Species { get; }
        public int BirthYear { get; }
        public bool IsAdopted { get; private set; }

        public Pet(int id, string name, string species, int birthYear)
        {
            Id = id;
            Name = name;
            Species = species;
            BirthYear = birthYear;
            IsAdopted = false;
        }

        public int GetAge()
        {
            return DateTime.Now.Year - BirthYear;
        }

        public void Adopt()
        {
            IsAdopted = true;
        }

        public override string ToString()
        {
            return $"{Name} - {Species} - {GetAge()} years old";
        }
    }
}
