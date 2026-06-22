import { Component, inject, OnInit } from '@angular/core';
import { RouterLink, Router } from '@angular/router';
import { ProductosServices } from '../services/productos.services';
import { AuthService } from '../services/auth.service';
import { IProducto } from '../interfaces/iproducto';

@Component({
  selector: 'app-productos',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './productos.html',
  styleUrl: './productos.css',
})
export class Productos implements OnInit {
  lista: IProducto[] = [];
  userName: string = '';
  
  private readonly productosServicio = inject(ProductosServices);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  ngOnInit(): void {
    const user = this.authService.getCurrentUser();
    this.userName = user?.userName || 'Usuario';
    this.cargarProductos();
  }

  cargarProductos() {
    this.productosServicio.todos().subscribe({
      next: (productos) => {
        this.lista = productos;
      },
      error: (er) => {
        console.log("No se pudo cargar productos", er);
      }
    });
  }

  cerrarSesion() {
    this.authService.logout().subscribe({
      next: () => {
        this.router.navigate(['/login']);
      },
      error: (err) => {
        console.error('Error al cerrar sesión', err);       
        this.router.navigate(['/login']);
      }
    });
  }

  eliminarProducto(id: number) {
    if (confirm('¿Estás seguro de eliminar este producto?')) {
      this.productosServicio.eliminar(id).subscribe({
        next: () => {
          this.cargarProductos();
        },
        error: (err) => {
          console.error('Error al eliminar', err);
        }
      });
    }
  }
}