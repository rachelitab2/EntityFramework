using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EntityFramework.Data;
using EntityFramework.Models;
using System.Collections.ObjectModel;

namespace EntityFramework.ViewModels
{
    public partial class MainWindowViewModel : ObservableObject
    {
        private readonly AppDbContext _context; //para acceder a la base de datos

        [ObservableProperty] // para actualizar la UI automaticamente en real time 
        private ObservableCollection<Product> _products; //hacer una lista de producto , esta en miniscuola porque
                                                         //crea una propiedad publica en mayuscuasla 

        [ObservableProperty]// Nuevo nombre producto, igual
        private string _newProductName;

        public MainWindowViewModel()// inicializar la base de datos creada 
        {
            _context = new AppDbContext();
            _context.Database.EnsureCreated();// si la DB no esta creada el lo que hace es que la crea 
            LoadProducts();//caragar productos
        }

        private void LoadProducts()//cargar productos desde la base de datos
        {
            var list = _context.Products.ToList();
            Products = new ObservableCollection<Product>(list);//para que cuando hagamos cambios se actualice automaticamente
        }

       [RelayCommand]
        private void AddProduct()
        {
            if (string.IsNullOrWhiteSpace(NewProductName))
                return;


            var p = new Product { Name = NewProductName }; //crear nuevo producto
            _context.Products.Add(p); //agregar o anadir a la base de datos
            _context.SaveChanges();//guardar o validar cambios en la base de datos

            Products.Add(p);
            NewProductName = string.Empty;


        }
    }
}