1) Opis projektu

Program uruchamia się automatycznie. Scenariusz demonstracyjny znajduje się w pliku Program.cs.

2) Struktura projektu
   
2.1) Domain
  Folder Domain/Entities zawiera wszystkie encje systemu, uporządkowane w podfolderach wraz z klasami bazowymi (abstrakcyjnymi).
  Folder Enums zawiera typy wyliczeniowe opisujące właściwości obiektów, co umożliwia łatwe rozszerzanie systemu.
  Folder Exception zawiera własne wyjątki stworzone na potrzeby projektu.

2.2) System
  Folder System zawiera logikę biznesową aplikacji.
  Użytkownik korzysta z klasy Service, która przekazuje dane do SystemLoan.
  Klasa LoanData odpowiada za przechowywanie danych dotyczących wypożyczeń.

3) Uwagi

Projekt został przygotowany jako demonstracja działania systemu wypożyczeń sprzętu.
