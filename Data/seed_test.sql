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

-- short descriptions, only where there is none
UPDATE Book SET Description=N'Un aviateur en panne dans le désert rencontre un petit prince venu d''une autre planète. Un conte sur l''amitié, l''amour et le regard des grandes personnes.' WHERE BookName LIKE N'Le Petit Prince' AND Description IS NULL;
UPDATE Book SET Description=N'Dans un État qui surveille tout, Winston Smith ose penser par lui-même. Un roman sur la surveillance, la propagande et la manipulation de la vérité.' WHERE BookName LIKE N'1984' AND Description IS NULL;
UPDATE Book SET Description=N'Le parcours de Jean Valjean, ancien forçat en quête de rédemption, dans la France du XIXe siècle. Une grande fresque sur la justice et la misère.' WHERE BookName LIKE N'Les Misérables' AND Description IS NULL;
UPDATE Book SET Description=N'Du big bang aux trous noirs, Stephen Hawking explique au grand public les grandes questions sur l''origine et le destin de l''Univers.' WHERE BookName LIKE N'Une brève histoire du temps' AND Description IS NULL;
UPDATE Book SET Description=N'Une histoire de l''humanité, des premiers Homo sapiens à nos jours, à travers les révolutions cognitive, agricole et scientifique.' WHERE BookName LIKE N'Sapiens%' AND Description IS NULL;
UPDATE Book SET Description=N'Des principes et des exemples pour écrire un code lisible, simple à maintenir et à faire évoluer.' WHERE BookName LIKE N'Clean Code' AND Description IS NULL;
UPDATE Book SET Description=N'Le jour de ses onze ans, Harry découvre qu''il est un sorcier et entre à l''école de Poudlard, où l''attendent amis et mystères.' WHERE BookName LIKE N'Harry Potter%' AND Description IS NULL;
UPDATE Book SET Description=N'Dans un dialogue mené par Socrate, Platon s''interroge sur la justice et imagine la cité idéale. On y trouve l''allégorie de la caverne.' WHERE BookName LIKE N'La République' AND Description IS NULL;
UPDATE Book SET Description=N'Des conseils concrets pour progresser dans le métier de développeur : méthodes de travail, conception et responsabilité.' WHERE BookName LIKE N'The Pragmatic Programmer' AND Description IS NULL;
UPDATE Book SET Description=N'Chassé de son château, le naïf Candide parcourt le monde et met à l''épreuve l''optimisme de son maître Pangloss. Un conte philosophique plein d''ironie.' WHERE BookName LIKE N'Candide' AND Description IS NULL;
UPDATE Book SET Description=N'Dans le Paris du XVe siècle, les destins d''Esmeralda, de Quasimodo et de Frollo se croisent à l''ombre de la cathédrale.' WHERE BookName LIKE N'Notre-Dame de Paris' AND Description IS NULL;
UPDATE Book SET Description=N'Emma Bovary, déçue par sa vie de province, poursuit les rêves romanesques nés de ses lectures.' WHERE BookName LIKE N'Madame Bovary' AND Description IS NULL;
UPDATE Book SET Description=N'À bord du Nautilus, le professeur Aronnax explore les océans avec l''énigmatique capitaine Nemo.' WHERE BookName LIKE N'Vingt mille lieues sous les mers' AND Description IS NULL;
UPDATE Book SET Description=N'Après la guerre de Sécession, un club d''artilleurs entreprend d''envoyer un projectile habité vers la Lune.' WHERE BookName LIKE N'De la Terre à la Lune' AND Description IS NULL;
UPDATE Book SET Description=N'Un savant voyage jusqu''en l''an 802 701 et découvre une humanité séparée en deux espèces.' WHERE BookName LIKE N'La Machine à explorer le temps' AND Description IS NULL;
UPDATE Book SET Description=N'Un traité de stratégie de la Chine ancienne : connaître soi-même et l''adversaire, et vaincre si possible sans combattre.' WHERE BookName LIKE N'L''Art de la guerre' AND Description IS NULL;
UPDATE Book SET Description=N'L''introduction d''Ibn Khaldoun à son histoire universelle, une réflexion pionnière sur les sociétés, le pouvoir et l''économie.' WHERE BookName LIKE N'La Muqaddima' AND Description IS NULL;
UPDATE Book SET Description=N'Un classique qui présente les techniques et les recettes de la cuisine française, expliquées pas à pas.' WHERE BookName LIKE N'Mastering the Art of French Cooking' AND Description IS NULL;
UPDATE Book SET Description=N'Samin Nosrat montre comment le sel, le gras, l''acide et la chaleur suffisent pour comprendre et réussir sa cuisine.' WHERE BookName LIKE N'Salt, Fat, Acid, Heat' AND Description IS NULL;
UPDATE Book SET Description=N'Le livre de référence sur 23 modèles de conception réutilisables en programmation orientée objet.' WHERE BookName LIKE N'Design Patterns' AND Description IS NULL;
UPDATE Book SET Description=N'Un manuel complet sur la conception et l''analyse des algorithmes et des structures de données.' WHERE BookName LIKE N'Introduction to Algorithms' AND Description IS NULL;
