--use master
--go
--create database FoodieFiDB
--go
--use FoodieFiDB
--go


create table [User]
(
	Id int identity,
	Email nvarchar(256) not null unique,
	Username nvarchar(50) not null,
	[Name] nvarchar(100) not null,
	PasswordHash nvarchar(256) not null,
	PasswordSalt nvarchar(256) not null,
    Height float,
	[Weight] float,
	DateOfBirth Date,
	ProfilePictureUrl nvarchar(500),
	constraint PK_User primary key(Id),
)

go
create table Category
(
	Id int identity,
	[Name] nvarchar(100) not null,
	constraint PK_Category primary key(Id)
)

go
create table Recipe
(
	Id int identity,
	Title nvarchar(100) not null,
	ImageUrl nvarchar(500),
	Instructions text,
	CreatedAt datetime default getdate(),
	UserId int not null ,
	AverageRating float default(0),
	constraint PK_Recipe primary key(id),
	constraint FK_User_Recipe foreign key(UserId) references [User](Id) 
)

go
create table RecipeCategory
(
	RecipeId int not null,
	CategoryId int not null,
	constraint PK_RecipeCategory primary key(RecipeId,CategoryId),
	constraint FK_Recipe_RecipeCategory foreign key(RecipeId) references Recipe(Id),
	constraint FK_Category_RecipeCategory foreign key(CategoryId) references Category(Id)
)

go
create table Ingredient
(
	Id int identity,
	[Name] nvarchar(100) not null,
	CaloriesPerServing decimal(6,2) not null,
	Serving decimal(6,2) not null,
	Unit nvarchar(50) not null,
	constraint PK_Ingredient primary key(id)
)

go
create table RecipeIngredient
(
	Id int identity,
	RecipeId int not null,
	IngredientId int not null,
	Quantity float,
	constraint PK_RecipeIngredient primary key(Id),
	constraint FK_RecipeId_RecipeIngredient foreign key (RecipeId) references Recipe(Id) ,
	constraint FK_IngredientId_RecipeIngredient foreign key (IngredientId) references Ingredient(Id) 	
)

go
create table Comment
(
	Id int identity,
	[Text] nvarchar(1000) not null,
	CreatedAt datetime default getdate(),
	UserId int not null,
	RecipeId int not null,
	constraint PK_Comment primary key(id),
	constraint FK_User_Comment foreign key(UserId) references [User](Id),
	constraint FK_Recipe_Comment foreign key(RecipeId) references Recipe(Id) 
)

go
create table [Like]
(
	Id int identity,
	UserId int not null,
	RecipeId int not null,
	CreatedAt datetime default getdate(),
	constraint PK_Like primary key(id),
	constraint FK_User_Like foreign key(UserId) references [User](Id),
	constraint FK_Recipe_Like foreign key(RecipeId) references Recipe(Id) 
)

go
create table Rating
(
	Id int identity,
	Score int not null check(Score between 1 and 5),
	UserId int not null,
	RecipeId int not null,
	constraint PK_Rating primary key(id),
	constraint FK_User_Rating foreign key(UserId) references [User](Id) ,
	constraint FK_Recipe_Rating foreign key(RecipeId) references Recipe(Id)
)

go
create table Follow
(
	FollowerId int not null,
	FollowedId int not null,
	constraint PK_Follow primary key(FollowerId,FollowedId),
	constraint FK_Follower foreign key(FollowerId) references [User](Id),
	constraint FK_Followed foreign key(FollowedId) references [User](Id)

)


go

insert into Category ([Name]) values
('Breakfast'),
('Lunch'),
('Dinner'),
('Snacks'),
('Vegan'),
('Vegetarian'),
('High Protein'),
('Low Carb'),
('Gluten Free'),
('Desserts')












