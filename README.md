# Personal Library API - Book Tracker

A reading tracker where readers keep their own shelf of books from a shared catalog.

I'm building it to learn C# and .NET backend development by writing the code myself.

## Current state

A C# console app (.NET 8) with a simple menu. You can add books with their
title, author, genre, page count, reading status, rating and review, and list
the books you added. Book rules (for example, rating must be 1–5 and page count
must be greater than 0) live in the `Book` class, and invalid input is shown to
the user as a clear message.

## Where it's going

The app is moving to an ASP.NET Core Web API with a real database:

- **Catalog:** add, edit and view books, with duplicate checks (ISBN or title + author)

- **Discover:** search, filter, sort and paginate the catalog
- **Users:** register, log in, roles
- **My shelf:** add books to your shelf, track reading status, rate and review
- **Later:** recommendations ("readers of this also read...") and reading stats

## Tech

C# · .NET 8

## How to run

```bash
git clone https://github.com/feraye/PersonalLibrary.git
cd PersonalLibrary
dotnet run --project PersonalLibrary
```

## How I work

I plan the work as small user stories and build one feature at a time.
I'm practicing a branch and pull request workflow as the project grows.