USE VoitureSaada;
GO

-- 1. Insert New Collections
INSERT INTO Collections (Name, Description) VALUES 
('Nissan', 'Reliable Japanese engineering'),
('Dacia', 'Affordable and robust'),
('Mid-Range', 'Comfort and style at a good price'),
('Cheap', 'Budget-friendly options under 300 DH/day');

-- 2. Update Existing Cars with better Image Paths (assuming local defaults)
-- Fix Image Paths to simple filenames (Web App wIll append /images/)
UPDATE Cars SET ImagePath = 'dacia_logan.jpg', CollectionId = (SELECT Top 1 Id FROM Collections WHERE Name = 'Dacia') WHERE Brand = 'Dacia' AND Model = 'Logan';
UPDATE Cars SET ImagePath = 'dacia_sandero.jpg', CollectionId = (SELECT Top 1 Id FROM Collections WHERE Name = 'Cheap') WHERE Brand = 'Dacia' AND Model = 'Sandero';
UPDATE Cars SET ImagePath = 'nissan_micra.jpg', CollectionId = (SELECT Top 1 Id FROM Collections WHERE Name = 'Nissan') WHERE Brand = 'Nissan';
UPDATE Cars SET ImagePath = 'renault_clio.jpg', CollectionId = (SELECT Top 1 Id FROM Collections WHERE Name = 'Mid-Range') WHERE Brand = 'Renault';

-- 3. Add more Mock Cars
INSERT INTO Cars (Brand, Model, PricePerDay, Status, CollectionId, ImagePath) VALUES
('Nissan', 'Qashqai', 450, 'Available', (SELECT Top 1 Id FROM Collections WHERE Name = 'Nissan'), 'nissan_qashqai.jpg'),
('Dacia', 'Duster', 400, 'Available', (SELECT Top 1 Id FROM Collections WHERE Name = 'Mid-Range'), 'dacia_duster.jpg'),
('Peugeot', '208', 350, 'Rented', (SELECT Top 1 Id FROM Collections WHERE Name = 'Mid-Range'), 'peugeot_208.jpg'),
('Citroen', 'C3', 300, 'Available', (SELECT Top 1 Id FROM Collections WHERE Name = 'Cheap'), 'citroen_c3.jpg');
