# LawMax - Law Case Management System

## Project Overview
This is a modular ABP Framework-based law case management system with multi-tenancy support, built with .NET 8 and designed to work with an Angular frontend.

## ? Completed Components

### Backend (.NET 8 API)
- ? **Entities**: Lawyer, Case, Hearing with proper relationships
- ? **DbContext**: Entity Framework Core configuration with seed data
- ? **Controllers**: LawyersController, CasesController, HearingsController, TenantsController
- ? **DTOs**: Complete data transfer objects with validation
- ? **Services**: Application service layer following DDD principles
- ? **Multi-tenancy**: Domain tenant resolver with middleware
- ? **Database**: SQL Server with Entity Framework migrations
- ? **Swagger**: API documentation and testing interface
- ? **CORS**: Configured for Angular frontend

### Database Entities
1. **Lawyer** - FirstName, LastName, Email, Phone, LicenseNumber, Specialization
2. **Case** - CaseNumber, Title, Description, CaseType, Status, StartDate, EndDate, Client info
3. **Hearing** - Title, Description, HearingType, Status, ScheduledDate, Location, Judge

### API Endpoints
- `/api/lawyers` - CRUD operations for lawyers
- `/api/cases` - CRUD operations for cases
- `/api/hearings` - CRUD operations for hearings
- `/api/tenants` - Tenant management and switching

## ? Missing Components to Complete

### 1. Angular Frontend (Complete Implementation Needed)
```bash
# Create Angular application
ng new lawmax-frontend --routing --style=scss
cd lawmax-frontend

# Install Angular Material
ng add @angular/material

# Generate components
ng generate component lawyers/lawyer-list
ng generate component lawyers/lawyer-form
ng generate component lawyers/lawyer-detail
ng generate component cases/case-list
ng generate component cases/case-form
ng generate component cases/case-detail
ng generate component hearings/hearing-list
ng generate component hearings/hearing-form
ng generate component hearings/hearing-detail
ng generate component tenant-switcher

# Generate services
ng generate service services/lawyer
ng generate service services/case
ng generate service services/hearing
ng generate service services/tenant
```

### 2. Custom Theme Colors
In `angular-frontend/src/styles.scss`:
```scss
// Custom theme with specified colors
@use '@angular/material' as mat;

$primary-color: #325168;
$secondary-color: #d05d35;

$lawmax-primary: mat.define-palette((
  50: lighten($primary-color, 40%),
  100: lighten($primary-color, 30%),
  200: lighten($primary-color, 20%),
  300: lighten($primary-color, 10%),
  400: lighten($primary-color, 5%),
  500: $primary-color,
  600: darken($primary-color, 5%),
  700: darken($primary-color, 10%),
  800: darken($primary-color, 15%),
  900: darken($primary-color, 20%),
  contrast: (
    50: black,
    100: black,
    200: black,
    300: white,
    400: white,
    500: white,
    600: white,
    700: white,
    800: white,
    900: white,
  )
));

$lawmax-accent: mat.define-palette((
  50: lighten($secondary-color, 40%),
  100: lighten($secondary-color, 30%),
  200: lighten($secondary-color, 20%),
  300: lighten($secondary-color, 10%),
  400: lighten($secondary-color, 5%),
  500: $secondary-color,
  600: darken($secondary-color, 5%),
  700: darken($secondary-color, 10%),
  800: darken($secondary-color, 15%),
  900: darken($secondary-color, 20%),
  contrast: (
    50: black,
    100: black,
    200: black,
    300: white,
    400: white,
    500: white,
    600: white,
    700: white,
    800: white,
    900: white,
  )
));

$lawmax-theme: mat.define-light-theme((
  color: (
    primary: $lawmax-primary,
    accent: $lawmax-accent,
    warn: mat.define-palette(mat.$red-palette),
  )
));

@include mat.all-component-themes($lawmax-theme);
```

### 3. Angular Service Examples

#### Lawyer Service
```typescript
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class LawyerService {
  private apiUrl = 'https://localhost:7000/api/lawyers';

  constructor(private http: HttpClient) { }

  private getHeaders(): HttpHeaders {
    const tenant = localStorage.getItem('currentTenant') || 'tenant1';
    return new HttpHeaders().set('X-Tenant', tenant);
  }

  getLawyers(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl, { headers: this.getHeaders() });
  }

  getLawyer(id: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`, { headers: this.getHeaders() });
  }

  createLawyer(lawyer: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, lawyer, { headers: this.getHeaders() });
  }

  updateLawyer(id: number, lawyer: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${id}`, lawyer, { headers: this.getHeaders() });
  }

  deleteLawyer(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`, { headers: this.getHeaders() });
  }
}
```

### 4. Component Examples

#### Lawyer List Component
```typescript
import { Component, OnInit } from '@angular/core';
import { LawyerService } from '../services/lawyer.service';

@Component({
  selector: 'app-lawyer-list',
  template: `
    <div class="lawyer-list-container">
      <h2>Lawyers</h2>
      <button mat-raised-button color="primary" (click)="addLawyer()">
        Add New Lawyer
      </button>
      
      <mat-table [dataSource]="lawyers" class="mat-elevation-z8">
        <ng-container matColumnDef="name">
          <th mat-header-cell *matHeaderCellDef>Name</th>
          <td mat-cell *matCellDef="let lawyer">{{lawyer.fullName}}</td>
        </ng-container>
        
        <ng-container matColumnDef="email">
          <th mat-header-cell *matHeaderCellDef>Email</th>
          <td mat-cell *matCellDef="let lawyer">{{lawyer.email}}</td>
        </ng-container>
        
        <ng-container matColumnDef="specialization">
          <th mat-header-cell *matHeaderCellDef>Specialization</th>
          <td mat-cell *matCellDef="let lawyer">{{lawyer.specialization}}</td>
        </ng-container>
        
        <ng-container matColumnDef="activeCases">
          <th mat-header-cell *matHeaderCellDef>Active Cases</th>
          <td mat-cell *matCellDef="let lawyer">{{lawyer.activeCases}}</td>
        </ng-container>
        
        <ng-container matColumnDef="actions">
          <th mat-header-cell *matHeaderCellDef>Actions</th>
          <td mat-cell *matCellDef="let lawyer">
            <button mat-icon-button (click)="editLawyer(lawyer.id)">
              <mat-icon>edit</mat-icon>
            </button>
            <button mat-icon-button (click)="deleteLawyer(lawyer.id)">
              <mat-icon>delete</mat-icon>
            </button>
          </td>
        </ng-container>
        
        <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
        <tr mat-row *matRowDef="let row; columns: displayedColumns;"></tr>
      </mat-table>
    </div>
  `
})
export class LawyerListComponent implements OnInit {
  lawyers: any[] = [];
  displayedColumns: string[] = ['name', 'email', 'specialization', 'activeCases', 'actions'];

  constructor(private lawyerService: LawyerService) { }

  ngOnInit(): void {
    this.loadLawyers();
  }

  loadLawyers(): void {
    this.lawyerService.getLawyers().subscribe(data => {
      this.lawyers = data;
    });
  }

  addLawyer(): void {
    // Navigate to lawyer form
  }

  editLawyer(id: number): void {
    // Navigate to lawyer form with ID
  }

  deleteLawyer(id: number): void {
    // Show confirmation dialog and delete
  }
}
```

## Setup Instructions

### Backend Setup
1. Restore NuGet packages: `dotnet restore`
2. Update connection string in `appsettings.json`
3. Run the application: `dotnet run`
4. Access Swagger UI at: `https://localhost:7000`

### Frontend Setup (To be implemented)
1. Install Node.js and Angular CLI
2. Create Angular application with the commands above
3. Implement the components and services
4. Configure routing and state management
5. Apply the custom theme colors
6. Run: `ng serve`

### Multi-tenancy Testing
1. Use Swagger UI to test APIs
2. Add `X-Tenant` header with values: `tenant1`, `tenant2`, or `tenant3`
3. Or use query parameter: `?tenant=tenant1`

### Database
- Main database: `LawMaxDb`
- Tenant databases: `LawMaxDb_Tenant1`, `LawMaxDb_Tenant2`, `LawMaxDb_Tenant3`

## Features Implemented
- ? Multi-tenant architecture with domain resolver
- ? Complete CRUD operations for all entities
- ? Entity relationships and business rules
- ? Swagger documentation
- ? Seed data for testing
- ? DDD-based service layer
- ? Proper validation and error handling

## Next Steps
1. Complete Angular frontend implementation
2. Add authentication and authorization
3. Implement file upload for case documents
4. Add reporting and dashboard features
5. Deploy to production environment