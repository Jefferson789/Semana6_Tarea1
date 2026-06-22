import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ProductosServices } from '../../services/productos.services'; 
import { IProducto } from '../../interfaces/iproducto';

@Component({
  selector: 'app-insertar-productos',
  standalone: true,
  imports: [FormsModule, RouterLink], 
  templateUrl: './insertar-productos.html',
  styleUrl: './insertar-productos.css'
})
export class InsertarProductos {
  private productosServicio = inject(ProductosServices);
  private router = inject(Router);
  
  nuevoProducto: IProducto = {
    id: 0, 
    nombre: '',
    descripcion: '',
    categoria: '',
    pesoKg: 0
  };

  guardar() {
    this.productosServicio.insertar(this.nuevoProducto).subscribe({
      next: (res) => {
        console.log('Producto insertado exitosamente', res);
       
        this.router.navigate(['/']); 
      },
      error: (err) => {
        console.error('Error al insertar el producto', err);
        alert('Error al guardar el producto. Revisa la consola para más detalles.');
      }
    });
  }
}