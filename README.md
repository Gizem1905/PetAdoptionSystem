# 🐾 Pet Adoption System
Project Overview

In this project, I have developed a simple desktop application for an imaginary pet adoption center.
The application manages pets available for adoption, customers who want to adopt pets, and the adoption process itself.

This project is designed as a term project assignment and represents a small-scale simulation of a real-life application, rather than a full production system.

The main purpose of the project is to demonstrate object-oriented programming principles, proper class design, and the development of a graphical user interface using C#.

# Class Design

The application is built around three model classes, each representing a real-life object:

- Pet

- Customer

- Adoption

While designing these classes, I followed the principle that a class should only include the attributes and state information that are necessary for the application to function.

# Pet Class

The Pet class represents an animal that can be adopted.

It contains identifying attributes such as:

- Name

- Species

- Birth-related age information

In addition, it includes an operational state:

- Whether the pet has been adopted or not

Instead of allowing the adoption state to be changed directly from outside the class, the Pet class provides a method to perform the adoption operation.
This ensures that changes to the object’s state are made through class behavior, not by direct external manipulation.

Unnecessary real-world details (such as medical records or registration documents) are intentionally excluded to keep the design simple and focused.

# Customer Class

The Customer class represents a person who adopts a pet.

It stores only the essential identifying information required by the application, such as:

- Name

- Contact details

A customer object does not store adoption details directly.
This reflects real-life behavior, where the adoption itself is a separate process rather than a property of the customer.

# Adoption Class

The Adoption class represents the adoption process.

It associates a pet with a customer and records the adoption date.
This class exists to represent the operation itself, rather than extending the Pet or Customer classes with unnecessary responsibilities.

Only the information that needs to be recorded is stored, avoiding redundant data and keeping the design clean.

# Application Behavior

The application allows the user to:

- Add new pets

- View available pets

- Select a pet and adopt it for a customer

- Track completed adoptions

All operations are performed through methods, ensuring that objects change state in a controlled and meaningful way.

# User Interface

The application includes a graphical user interface developed using WPF.

The interface is designed to be:

- Easy to use

- Visually clear

- Suitable for demonstrating application functionality

Visual elements dynamically reflect changes in the application state, such as pets being adopted.

Screenshots and/or a screen recording are included to demonstrate that the application functions correctly.

# Scope and Limitations

This project is intentionally limited in scope.

In a real-world pet adoption system:

- Data would be stored in a database

- Adoption history would be permanent

- Additional validation and security would be required

For this assignment, the focus is on class modeling, object interaction, and GUI-based application development.

# Submission Notes

- Screenshots or videos demonstrating application functionality are included in the project folder

- A link to a longer demo video is provided in the submitted document, if applicable

# Student Information

- Student Name: Gizem Gündoğdu
- Student Number: 225060021

- Course: SWE305

- Project Type: Desktop GUI Application

- Language: C#
