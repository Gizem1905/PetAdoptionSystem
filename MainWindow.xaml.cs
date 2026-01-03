using System.Collections.Generic;
using System.Windows;
using PetAdoptionSystem.Models;

namespace PetAdoptionSystem
{
    public partial class MainWindow : Window
    {
        private List<Pet> pets = new List<Pet>();
        private int petIdCounter = 1;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void AddPet_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtBirthYear.Text, out int birthYear))
            {
                MessageBox.Show("Birth year must be a number!");
                return;
            }

            Pet pet = new Pet(
                petIdCounter++,
                txtPetName.Text,
                txtSpecies.Text,
                birthYear
            );

            pets.Add(pet);
            lstPets.Items.Add(pet);

            txtPetName.Clear();
            txtSpecies.Clear();
            txtBirthYear.Clear();
        }

        private void AdoptPet_Click(object sender, RoutedEventArgs e)
        {
            if (lstPets.SelectedItem is not Pet selectedPet)
            {
                MessageBox.Show("Select a pet first!");
                return;
            }

            Customer customer = new Customer(
                txtCustomerName.Text,
                txtPhone.Text
            );

            selectedPet.Adopt();

            Adoption adoption = new Adoption(selectedPet, customer);
            lstAdoptions.Items.Add(adoption);

            lstPets.Items.Remove(selectedPet);

            txtCustomerName.Clear();
            txtPhone.Clear();
        }
    }
}
