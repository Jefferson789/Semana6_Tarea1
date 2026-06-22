import { Component, OnInit, OnDestroy, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';

import { ProductosServices } from '../../services/productos.services';   
import { IProducto } from '../../interfaces/iproducto';

@Component({
  selector: 'app-editar-productos',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './editar-productos.html',
  styleUrl: './editar-productos.css',
})
export class EditarProductos implements OnInit, OnDestroy {

  private destroy$ = new Subject<void>();
  
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router); 
  private readonly productosService = inject(ProductosServices);
  private readonly fb = inject(FormBuilder);

  form: FormGroup;
  id: number = 0;
  cargando = false;

  constructor() {
    this.form = this.fb.group({
      id: [0],
      nombre: ['', Validators.required],
      descripcion: [''],
      categoria: ['', Validators.required], // Agregado required
      pesoKg: [0, [Validators.required, Validators.min(0)]],
    });
  }

  ngOnInit() {
    this.route.params
      .pipe(takeUntil(this.destroy$))
      .subscribe(params => {
        this.id = +params['id']; 
        if (this.id > 0) {
          this.cargarProducto(this.id);
        }
      });
  }

  volver() {
    this.router.navigate(['/']); 
  }

  cargarProducto(id: number) {
    this.cargando = true;
    this.productosService.getById(id).subscribe({
      next: (producto) => {
        this.form.patchValue(producto);
        this.cargando = false;
      },
      error: (err) => {
        console.error('Error al cargar producto', err);
        this.cargando = false;
        alert('No se pudo cargar el producto');
      }
    });
  }

  guardar() {
    if (this.form.invalid) {
      alert('Por favor completa los campos obligatorios');
      return;
    }

    this.cargando = true;
    const producto = this.form.value as IProducto;

    this.productosService.update(producto).subscribe({
      next: () => {
        alert('Producto actualizado correctamente');
        this.volver(); // Después de guardar, regresamos a la lista
      },
      error: (err) => {
        console.error('Error al actualizar', err);
        alert('Error al guardar el producto');
        this.cargando = false;
      }
    });
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
