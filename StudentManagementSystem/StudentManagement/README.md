# 📘 Student Management System — Part 1

## 🎯 Goal

Learn how to bind dropdown data to a ViewModel in ASP.NET Core MVC and use that data to populate a registration form.

## 📚 Topics Covered

### 1. ADDING ENTITY MODEL

    Defines the database structure using EF Core

Includes Student & Subject models

### 2. ADDING VIEW MODEL

Used only for the UI layer

Holds form fields + list of selectable subjects

### 3. ADDING SEED DATA INTO APPLICATIONCONTEXT FILE

Inserts default subjects into the database

Uses ModelBuilder.HasData() inside OnModelCreating()

### 4. BINDING VIEW MODEL WITH CONTROLLER & ACCESSIND DB SEED DATA IN VIEW MODEL

Loads subject list from DB

Populates dropdown using SelectListItem

Accepts form submission and maps ViewModel → Entity

## 🔄 Workflow Overview

### ✔ Step 1 — User visits Registration Page

Controller loads subjects → passes data into ViewModel → View shows dropdown.

### ✔ Step 2 — User submits the form

ViewModel gets the user-selected subject IDs.

### ✔ Step 3 — Controller maps ViewModel → Entity

Selected subjects are fetched from DB and attached to Student entity.

### ✔ Step 4 — Entity saved to database

EF Core saves Student + its selected subjects.

## 📊 Flow Diagram

(Refer to handwritten notes or provided diagram)
