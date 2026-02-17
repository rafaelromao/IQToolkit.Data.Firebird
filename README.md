# IQToolkit.Data.Firebird

> **Disclaimer**: This code is being published for portfolio purposes only. It is not intended to be used in new projects and is no longer maintained.

## Overview

This is a Firebird database driver for [IQToolkit](https://github.com/mattwar/iqtoolkit), a simple ORM (object-relational mapper) that allows you to access and manipulate data stored in database tables using LINQ queries against queryable sequences of classes you define.

## Background

This driver was created around **2007**, at a time when LINQ (Language Integrated Query) was still a relatively new technology introduced with C# 3.0 and .NET 3.5, and **Entity Framework did not exist yet**. The only ORM options available were NHibernate and a few commercial products. IQToolkit was developed by Matt Warren as a pioneering open-source solution for building LINQ IQueryable providers.

The goal of this project was to enable developers to write type-safe database queries using LINQ syntax against Firebird databases, long before Entity Framework became the standard ORM in the .NET ecosystem.

## Architecture

The driver consists of three main components:

- **FirebirdLanguage** (`FirebirdLanguage.cs`): Defines Firebird-specific query language settings, type mappings, and SQL formatting rules.
- **FirebirdFormatter** (`FirebirdFormatter.cs`): Translates expression trees into Firebird-compatible SQL syntax.
- **FirebirdQueryProvider** (`FirebirdQueryProvider.cs`): The core provider that handles database connections, command execution, and result mapping using the Firebird ADO.NET driver (`FirebirdSql.Data.FirebirdClient`).

## Dependencies

- `IQToolkit` - Core ORM framework (not included)
- `FirebirdSql.Data.FirebirdClient` - Firebird ADO.NET provider

## Usage Example

```csharp
var provider = new FirebirdQueryProvider(connection, mapping);

// Define an entity class
public class Customer
{
    public string CustomerID;
    public string ContactName;
    public string Phone;
}

// Query using LINQ
var query = from c in provider.GetTable<Customer>() 
            where c.ContactName.StartsWith("Maria")
            select c;

var results = query.ToList();
```

## License

Creative Commons Attribution 4.0 International (CC BY 4.0) - See [LICENSE](LICENSE) file for details.

## Resources

- [IQToolkit GitHub](https://github.com/mattwar/iqtoolkit)
- [IQToolkit Documentation](https://github.com/mattwar/iqtoolkit/blob/original/HOWTO.md)
- [Firebird Database](https://firebirdsql.org/)
