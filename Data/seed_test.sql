-- Test data. Safe to run several times.
SET NOCOUNT ON;
IF NOT EXISTS (SELECT 1 FROM Genre WHERE GenreName=N'Roman') INSERT INTO Genre(GenreName) VALUES(N'Roman');
IF NOT EXISTS (SELECT 1 FROM Book WHERE BookName=N'Candide')
BEGIN
  INSERT INTO Book(BookName,AuthorName,Price,Image,GenreId) SELECT TOP 1 N'Candide',N'Voltaire',18,N'test-01.jpg',Id FROM Genre WHERE GenreName=N'Roman';
  INSERT INTO Stock(BookId,Quantity) VALUES(SCOPE_IDENTITY(),12);
END
IF NOT EXISTS (SELECT 1 FROM Genre WHERE GenreName=N'Roman') INSERT INTO Genre(GenreName) VALUES(N'Roman');
IF NOT EXISTS (SELECT 1 FROM Book WHERE BookName=N'Notre-Dame de Paris')
BEGIN
  INSERT INTO Book(BookName,AuthorName,Price,Image,GenreId) SELECT TOP 1 N'Notre-Dame de Paris',N'Victor Hugo',32,N'test-02.jpg',Id FROM Genre WHERE GenreName=N'Roman';
  INSERT INTO Stock(BookId,Quantity) VALUES(SCOPE_IDENTITY(),8);
END
IF NOT EXISTS (SELECT 1 FROM Genre WHERE GenreName=N'Roman') INSERT INTO Genre(GenreName) VALUES(N'Roman');
IF NOT EXISTS (SELECT 1 FROM Book WHERE BookName=N'Madame Bovary')
BEGIN
  INSERT INTO Book(BookName,AuthorName,Price,Image,GenreId) SELECT TOP 1 N'Madame Bovary',N'Gustave Flaubert',24,N'test-03.jpg',Id FROM Genre WHERE GenreName=N'Roman';
  INSERT INTO Stock(BookId,Quantity) VALUES(SCOPE_IDENTITY(),6);
END
IF NOT EXISTS (SELECT 1 FROM Genre WHERE GenreName=N'Science-Fiction') INSERT INTO Genre(GenreName) VALUES(N'Science-Fiction');
IF NOT EXISTS (SELECT 1 FROM Book WHERE BookName=N'Vingt mille lieues sous les mers')
BEGIN
  INSERT INTO Book(BookName,AuthorName,Price,Image,GenreId) SELECT TOP 1 N'Vingt mille lieues sous les mers',N'Jules Verne',29,N'test-04.jpg',Id FROM Genre WHERE GenreName=N'Science-Fiction';
  INSERT INTO Stock(BookId,Quantity) VALUES(SCOPE_IDENTITY(),15);
END
IF NOT EXISTS (SELECT 1 FROM Genre WHERE GenreName=N'Science-Fiction') INSERT INTO Genre(GenreName) VALUES(N'Science-Fiction');
IF NOT EXISTS (SELECT 1 FROM Book WHERE BookName=N'De la Terre à la Lune')
BEGIN
  INSERT INTO Book(BookName,AuthorName,Price,Image,GenreId) SELECT TOP 1 N'De la Terre à la Lune',N'Jules Verne',22,N'test-05.jpg',Id FROM Genre WHERE GenreName=N'Science-Fiction';
  INSERT INTO Stock(BookId,Quantity) VALUES(SCOPE_IDENTITY(),9);
END
IF NOT EXISTS (SELECT 1 FROM Genre WHERE GenreName=N'Science-Fiction') INSERT INTO Genre(GenreName) VALUES(N'Science-Fiction');
IF NOT EXISTS (SELECT 1 FROM Book WHERE BookName=N'La Machine à explorer le temps')
BEGIN
  INSERT INTO Book(BookName,AuthorName,Price,Image,GenreId) SELECT TOP 1 N'La Machine à explorer le temps',N'H. G. Wells',21,N'test-06.jpg',Id FROM Genre WHERE GenreName=N'Science-Fiction';
  INSERT INTO Stock(BookId,Quantity) VALUES(SCOPE_IDENTITY(),0);
END
IF NOT EXISTS (SELECT 1 FROM Genre WHERE GenreName=N'Histoire') INSERT INTO Genre(GenreName) VALUES(N'Histoire');
IF NOT EXISTS (SELECT 1 FROM Book WHERE BookName=N'L''Art de la guerre')
BEGIN
  INSERT INTO Book(BookName,AuthorName,Price,Image,GenreId) SELECT TOP 1 N'L''Art de la guerre',N'Sun Tzu',16,N'test-07.jpg',Id FROM Genre WHERE GenreName=N'Histoire';
  INSERT INTO Stock(BookId,Quantity) VALUES(SCOPE_IDENTITY(),20);
END
IF NOT EXISTS (SELECT 1 FROM Genre WHERE GenreName=N'Histoire') INSERT INTO Genre(GenreName) VALUES(N'Histoire');
IF NOT EXISTS (SELECT 1 FROM Book WHERE BookName=N'La Muqaddima')
BEGIN
  INSERT INTO Book(BookName,AuthorName,Price,Image,GenreId) SELECT TOP 1 N'La Muqaddima',N'Ibn Khaldoun',48,N'test-08.jpg',Id FROM Genre WHERE GenreName=N'Histoire';
  INSERT INTO Stock(BookId,Quantity) VALUES(SCOPE_IDENTITY(),5);
END
IF NOT EXISTS (SELECT 1 FROM Genre WHERE GenreName=N'Cuisine') INSERT INTO Genre(GenreName) VALUES(N'Cuisine');
IF NOT EXISTS (SELECT 1 FROM Book WHERE BookName=N'Mastering the Art of French Cooking')
BEGIN
  INSERT INTO Book(BookName,AuthorName,Price,Image,GenreId) SELECT TOP 1 N'Mastering the Art of French Cooking',N'Julia Child',39,N'test-09.jpg',Id FROM Genre WHERE GenreName=N'Cuisine';
  INSERT INTO Stock(BookId,Quantity) VALUES(SCOPE_IDENTITY(),10);
END
IF NOT EXISTS (SELECT 1 FROM Genre WHERE GenreName=N'Cuisine') INSERT INTO Genre(GenreName) VALUES(N'Cuisine');
IF NOT EXISTS (SELECT 1 FROM Book WHERE BookName=N'Salt, Fat, Acid, Heat')
BEGIN
  INSERT INTO Book(BookName,AuthorName,Price,Image,GenreId) SELECT TOP 1 N'Salt, Fat, Acid, Heat',N'Samin Nosrat',34,N'test-10.jpg',Id FROM Genre WHERE GenreName=N'Cuisine';
  INSERT INTO Stock(BookId,Quantity) VALUES(SCOPE_IDENTITY(),7);
END
IF NOT EXISTS (SELECT 1 FROM Genre WHERE GenreName=N'Programmation') INSERT INTO Genre(GenreName) VALUES(N'Programmation');
IF NOT EXISTS (SELECT 1 FROM Book WHERE BookName=N'Design Patterns')
BEGIN
  INSERT INTO Book(BookName,AuthorName,Price,Image,GenreId) SELECT TOP 1 N'Design Patterns',N'Erich Gamma',55,N'test-11.jpg',Id FROM Genre WHERE GenreName=N'Programmation';
  INSERT INTO Stock(BookId,Quantity) VALUES(SCOPE_IDENTITY(),11);
END
IF NOT EXISTS (SELECT 1 FROM Genre WHERE GenreName=N'Programmation') INSERT INTO Genre(GenreName) VALUES(N'Programmation');
IF NOT EXISTS (SELECT 1 FROM Book WHERE BookName=N'Introduction to Algorithms')
BEGIN
  INSERT INTO Book(BookName,AuthorName,Price,Image,GenreId) SELECT TOP 1 N'Introduction to Algorithms',N'Thomas H. Cormen',47,N'test-12.jpg',Id FROM Genre WHERE GenreName=N'Programmation';
  INSERT INTO Stock(BookId,Quantity) VALUES(SCOPE_IDENTITY(),4);
END
-- give stock to books that have none
INSERT INTO Stock(BookId,Quantity) SELECT Id,10 FROM Book b WHERE NOT EXISTS (SELECT 1 FROM Stock s WHERE s.BookId=b.Id);
