-- Encodage : évite les accents cassés (Pénicilline, Généraliste...)
SET NAMES utf8mb4;

-- TABLES "PARENTS" (Sans clés étrangères)
CREATE TABLE PATIENT (
    numPatient INT AUTO_INCREMENT PRIMARY KEY,
    nom VARCHAR(50) NOT NULL,
    prenom VARCHAR(50) NOT NULL,
    dateNaissance DATE NOT NULL,
    numeroSecu CHAR(13) UNIQUE NOT NULL,
    sexe VARCHAR(20) NULL,
    pathologies TEXT NULL
);

CREATE TABLE MEDECIN (
    numMedecin INT AUTO_INCREMENT PRIMARY KEY,
    nom VARCHAR(50) NOT NULL,
    prenom VARCHAR(50) NOT NULL,
    dateNaissance DATE NOT NULL,
    numeroRPPS VARCHAR(15) UNIQUE NOT NULL,
    specialite VARCHAR(100) NULL
);

CREATE TABLE MEDICAMENT (
    codeMedicament INT AUTO_INCREMENT PRIMARY KEY,
    nom VARCHAR(100) NOT NULL,
    dosage VARCHAR(20) NULL,
    unite VARCHAR(20) NULL
);

CREATE TABLE ALLERGIE (
    codeAllergie INT AUTO_INCREMENT PRIMARY KEY,
    libelle VARCHAR(50) UNIQUE NOT NULL
);

-- Molécules actives (utilisées par la détection de contre-indication)
CREATE TABLE MOLECULE (
    idMolecule INT AUTO_INCREMENT PRIMARY KEY,
    nom VARCHAR(100) UNIQUE NOT NULL
);

-- TABLES "ENFANTS" (Avec clés étrangères)
CREATE TABLE ORDONNANCE (
    numOrdonnance INT AUTO_INCREMENT PRIMARY KEY,
    dateEmission DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    numPatient INT NOT NULL,
    numMedecin INT NOT NULL,
    FOREIGN KEY (numPatient) REFERENCES PATIENT(numPatient) ON DELETE RESTRICT,
    FOREIGN KEY (numMedecin) REFERENCES MEDECIN(numMedecin) ON DELETE RESTRICT
);

CREATE TABLE CONTENIR (
    numOrdonnance INT NOT NULL,
    codeMedicament INT NOT NULL,
    posologie VARCHAR(100) NOT NULL,
    dureeJours INT NOT NULL,
    PRIMARY KEY (numOrdonnance, codeMedicament),
    FOREIGN KEY (numOrdonnance) REFERENCES ORDONNANCE(numOrdonnance) ON DELETE CASCADE,
    FOREIGN KEY (codeMedicament) REFERENCES MEDICAMENT(codeMedicament) ON DELETE RESTRICT
);

CREATE TABLE ETRE_ALLERGIQUE (
    numPatient INT NOT NULL,
    codeAllergie INT NOT NULL,
    PRIMARY KEY (numPatient, codeAllergie),
    FOREIGN KEY (numPatient) REFERENCES PATIENT(numPatient) ON DELETE CASCADE,
    FOREIGN KEY (codeAllergie) REFERENCES ALLERGIE(codeAllergie) ON DELETE RESTRICT
);

CREATE TABLE CONTENIR_MOLECULE (
    codeMedicament INT NOT NULL,
    idMolecule INT NOT NULL,
    PRIMARY KEY (codeMedicament, idMolecule),
    FOREIGN KEY (codeMedicament) REFERENCES MEDICAMENT(codeMedicament) ON DELETE CASCADE,
    FOREIGN KEY (idMolecule) REFERENCES MOLECULE(idMolecule) ON DELETE RESTRICT
);

-- JEU DE TEST MINIMAL
-- Patients
INSERT INTO PATIENT (nom, prenom, dateNaissance, numeroSecu, sexe) VALUES
('DUPONT', 'Marie', '1985-03-14', '2850314123456', 'Femme'),
('LEROY', 'Jean', '1960-07-22', '1600722123456', 'Homme');

-- Médecins
INSERT INTO MEDECIN (nom, prenom, dateNaissance, numeroRPPS, specialite) VALUES
('DURAND', 'Marc', '1975-05-10', '12345678901', 'Généraliste'),
('MARTIN', 'Sophie', '1980-11-20', '10987654321', 'Cardiologue');

-- Médicaments et Allergies
INSERT INTO MEDICAMENT (nom, dosage, unite) VALUES
('Doliprane 500 mg', '500', 'mg'),
('Amoxicilline 1 g', '1', 'g');
INSERT INTO ALLERGIE (libelle) VALUES ('Pénicilline'), ('Aspirine');

-- Molécules : le nom doit être identique au libellé de l'allergie pour déclencher l'alerte
INSERT INTO MOLECULE (nom) VALUES ('Paracétamol'), ('Pénicilline'), ('Aspirine');
INSERT INTO CONTENIR_MOLECULE (codeMedicament, idMolecule) VALUES (1, 1), (2, 2);

-- Marie DUPONT est allergique à la Pénicilline
INSERT INTO ETRE_ALLERGIQUE (numPatient, codeAllergie) VALUES (1, 1);

-- Une ordonnance pour Marie DUPONT avec deux lignes
INSERT INTO ORDONNANCE (dateEmission, numPatient, numMedecin) VALUES ('2026-06-10 09:00:00', 1, 1);
INSERT INTO CONTENIR (numOrdonnance, codeMedicament, posologie, dureeJours) VALUES
(1, 1, '1 matin, midi et soir', 5),
(1, 2, '1 matin et soir', 7);
