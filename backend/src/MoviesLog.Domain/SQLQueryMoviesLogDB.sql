CREATE DATABASE MoviesLogDB 

USE MoviesLogDB 

--Administra la información de los usuarios registrados. 
create table Users( 
Id int primary key identity(1,1) not null, 
Username varchar(100) not null, 
Email varchar(150) unique not null, 
PasswordHash varchar(255) not null, 
Rol varchar(20) not null default 'Usuario' check (Rol in 
('Usuario', 'Admin')), 
RegistrationDate datetime not null default getdate() 
) 

--Lista de géneros disponibles para clasificar películas. 
create table Genres( 
Id int primary key identity(1,1) not null, 
GenreName varchar(100) unique not null 
) 

--Contiene el catálogo general administrado por el Admin.
create table Movies( 
Id int primary key identity(1,1) not null, 
Title varchar(200) not null, 
ReleaseYear int not null, 
Director varchar(100) not null, 
Synopsis varchar(max) null, 
PosterLink varchar(255) null, 
TrailerLink varchar(255) null, 
GenreId int not null, 
foreign key (GenreId) references Genres(Id) on delete cascade 
)

-- Películas que los usuarios desean ver. 
create table Watchlist ( 
Id int primary key identity(1,1) not null, 
UserId int not null, 
MovieId int not null, 
DateWatched datetime not null default getdate(), 
foreign key (UserId) references Users(Id) on delete cascade, 
foreign key (MovieId) references Movies(Id) on delete cascade 
)


-- Películas ya vistas con su calificación. 
CREATE TABLE History( 
Id int primary key identity(1,1) not null, 
UserId int not null, 
MovieId int not null, 
DateWatched datetime not null default getdate(), 
Rating int not null check (Rating between 1 and 10), 
foreign key (UserId) references Users(Id) on delete cascade, 
foreign key (MovieId) references Movies(Id) on delete cascade 
);


-- Insertar géneros base 
insert into Genres (GenreName) values  
('Acción'), ('Aventura'), ('Ciencia Ficción'), 
('Comedia'), ('Drama'), ('Romance'), ('Terror');


-- Insertar usuarios base (sin contraseñas reales, solo ejemplo) 
insert into Users (Username, Email, Passwordhash, Rol) values 
('Administrador', 'admin@movieslog.com', 'hash_admin', 'Admin'), 
('UsuarioDemo', 'usuario@movieslog.com', 'hash_user', 
'Usuario'); 


-- Insertar películas de ejemplo 
insert into Movies (Title, ReleaseYear, Director, Synopsis, 
PosterLink, TrailerLink, GenreId) 
values 
('Inception', 2010, 'Christopher Nolan', 'Un ladrón que roba 
secretos a través de los sueños.',  
'https://m.media
amazon.com/images/M/MV5BMjAxMzY3NjcxNF5BMl5BanBnXkFtZTcwNTI5OTM0
 Mw@@._V1_.jpg', 
'https://youtu.be/YoHD9XEInc0?si=mEkPny0Sg38XN9DK', (select Id 
from Genres where GenreName = 'Ciencia Ficción')),
('The Dark Knight', 2008, 'Christopher Nolan', 'Batman se 
enfrenta al Joker en una lucha por el alma de Gotham.', 
'https://m.media-amazon.com/images/S/pv-target
images/e9a43e647b2ca70e75a3c0af046c4dfdcd712380889779cbdc2c57d94
ab63902.jpg', 
'https://youtu.be/EXeTwQWrcwY?si=nUScNPCLQZCTw1PT', (select Id 
from Genres where GenreName = 'Acción')),

('Interstellar', 2014, 'Christopher Nolan', 'Exploradores viajan 
a través de un agujero de gusano en busca de un nuevo hogar para 
la humanidad.', 
'https://m.media
amazon.com/images/I/81v1NMJBrlL._AC_UF894,1000_QL80_.jpg', 
'https://youtu.be/UoSSbmD9vqc?si=U1c5JzziKBtSwU_H', (select Id 
from Genres where GenreName = 'Ciencia Ficción'))


-- Insertar registros en la Watchlist 
insert into Watchlist (UserId, MovieId) 
values 
((select Id from Users where Email = 'usuario@movieslog.com'), 
(select Id from Movies where Title = 'Inception')), 

((select Id from Users where Email = 'usuario@movieslog.com'), 
(select Id from Movies where Title = 'Interstellar')) -- Insertar registros en Historial 

insert into History (UserId, MovieId, Rating) 
values 
((select Id from Users where Email = 'usuario@movieslog.com'), 
(select Id from Movies where Title = 'The Dark Knight'), 9) 
print 'Base de datos "MoviesLogDB" creada exitosamente con 
tablas y datos de ejemplo.'

select * from Movies 