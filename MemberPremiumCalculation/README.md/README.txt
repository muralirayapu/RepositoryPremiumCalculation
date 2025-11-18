# MemberPremiumCalculation – MVC Project

## Overview
This project calculates monthly premiums based on:
- Name
- Age Next Birthday
- Date of Birth (MM/YYYY)
- Occupation
- Death Sum Insured

## Formula
Premium = (SumInsured * Factor * Age) / 1000 * 12

## Features
- MVC with clean architecture
- Mock API for occupations & factors
- SQL Server schema included
- Auto-update premium on field change
- AJAX partial rendering

## Tech
- ASP.NET MVC 6
- C#, HTML/CSS/JS
- SQL Server
- jQuery

## How to Run
1. Open solution in Visual Studio 2022
2. Restore NuGet packages
3. Run SQL script in SQL Server
4. Update connection string if DB is used
5. Run project

## Assumptions
- All fields mandatory
- Rating lookup stored in stub (or DB)
- DOB simplified to MM/YYYY
