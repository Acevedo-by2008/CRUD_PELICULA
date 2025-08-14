CREATE database PeliculasMalas 
go 
use PeliculasMalas 
go 

create table Peliculas(
idPeliculas  int primary key identity (1,1),
nombre varchar(50) not null,
director varchar(50) not null ,
fechaLanzamiento date
);




insert into Peliculas 
values 
('CRYPIPASTA ','DIEGO Espinoza','1994-09-23'),
('SHERK','DreamWorks','2001-05-18'),
('The dark knight','Christopher nolan','2008-07-18'),
('Fight Club','David Fincher','1999-10-15'),
('A silent place','Frank Darabont','1994-09-23');


select *from Peliculas