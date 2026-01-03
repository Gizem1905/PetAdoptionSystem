namespace PetAdoptionSystem.Models
{
    public class Adoption
    {
        public Pet Pet { get; }
        public Customer Customer { get; }
        public DateTime Date { get; }

        public Adoption(Pet pet, Customer customer)
        {
            Pet = pet;
            Customer = customer;
            Date = DateTime.Now;
            pet.Adopt();
        }

        public override string ToString()
        {
            return $"{Customer.Name} adopted {Pet.Name} ({Date.ToShortDateString()})";
        }
    }
}
