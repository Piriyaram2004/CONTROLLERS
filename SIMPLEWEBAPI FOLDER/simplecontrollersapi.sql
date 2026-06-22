create database ProductsDB
go
use ProductsDB
go
create table Products (id int , name varchar(100),price decimal(10,2))
go
insert into Products (id,name,price) values (1,'goku',300.00),(2,'gohn',500.00),(3,'soku',100.00)
go
select * from Products
