import { Routes } from '@angular/router';
import { Productos } from './productos/productos';
import { InsertarProductos } from './productos/insertar-productos/insertar-productos';
import { EliminarProductos } from './productos/eliminar-productos/eliminar-productos';
import { EditarProductos } from './productos/editar-productos/editar-productos';
import { authGuard } from './guards/auth.guard'; 

export const routes: Routes = [
    {
        path: 'login',
        loadComponent: () => import('./login/login.component').then(m => m.LoginComponent)
    },
    {
        path: '',
        component: Productos,
        pathMatch: "full",
        canActivate: [authGuard] 
    },
    {
        path: 'insertar',
        component: InsertarProductos,
        pathMatch: "full",
        canActivate: [authGuard] 
    },
    {
        path: 'editar/:id',
        component: EditarProductos,
        pathMatch: "full",
        canActivate: [authGuard] 
    },
    {
        path: 'eliminar',
        component: EliminarProductos,
        pathMatch: "full",
        canActivate: [authGuard] 
    },
   
    {
        path: '**',
        redirectTo: '/login'
    }
];