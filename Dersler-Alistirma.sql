CREATE TABLE #Dersler (
    DersId  INT IDENTITY(1,1) PRIMARY KEY,
    DersAdi NVARCHAR(100) NOT NULL
);

SELECT DersId, DersAdi FROM #Dersler;


INSERT INTO #Dersler (DersAdi)
VALUES (N'Veri Yapýlarý');

SELECT DersId, DersAdi FROM #Dersler;
