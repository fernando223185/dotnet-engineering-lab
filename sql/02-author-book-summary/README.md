# 02 - Author book summary

SQL Server script that summarizes published books per author in a fictional library.

## Requirements

- Create and populate the `Autores` and `Libros` tables.
- Query 1: every author with their published book count and total published pages, including authors with no books.
- Query 2: only authors with more than 100 published pages.

## Run

Execute `queries.sql` against a local practice database.

## Expected results

Query 1 (any row order):

| Author | Published books | Total pages |
| --- | --- | --- |
| Ana | 2 | 150 |
| Bruno | 0 | 0 |
| Carla | 0 | 0 |
| Diego | 1 | 100 |

Query 2 returns only Ana (2 books, 150 pages).

## Design decisions

_To be completed._

## Test results

_To be completed._
