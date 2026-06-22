import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { IProducto } from '../interfaces/iproducto';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ProductosServices {
  private readonly http = inject(HttpClient);
  private ruta: string = "https://localhost:7134/api/productosapi";

  todos(): Observable<IProducto[]> {   
    return this.http.get<IProducto[]>(this.ruta);
  }

  getById(id: number): Observable<IProducto> {
    return this.http.get<IProducto>(`${this.ruta}/${id}`);
  }

  insertar(producto: IProducto): Observable<IProducto> {
    return this.http.post<IProducto>(this.ruta, producto);
  }

  update(producto: IProducto): Observable<IProducto> {
    return this.http.put<IProducto>(`${this.ruta}/${producto.id}`, producto);
  }

  eliminar(id: number): Observable<void> {
    return this.http.delete<void>(`${this.ruta}/${id}`);
  }
}