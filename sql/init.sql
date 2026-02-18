create table image(
  id int PRIMARY KEY GENERATED ALWAYS AS IDENTITY NOT NULL,
  path varchar(300) NULL, 
  image bytea NULL
);