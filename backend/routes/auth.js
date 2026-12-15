const express = require('express');
const bcrypt = require('bcryptjs');
const { Pool } = require('pg');
require('dotenv').config({ path: '../.env' });

const router = express.Router();

const pool = new Pool({
  host: process.env.POSTGRES_HOST || 'localhost',
  port: process.env.POSTGRES_PORT || 5432,
  user: process.env.POSTGRES_USER,
  password: process.env.POSTGRES_PASSWORD,
  database: process.env.POSTGRES_DB,
});

const EMAIL_REGEX = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

router.post('/register', async (req, res) => {
  const { nom_usuari, correu, contrasenya } = req.body;

  if (!nom_usuari || !correu || !contrasenya) {
    return res.status(400).json({
      error: 'Dades incompletes',
      detall: 'Els camps nom_usuari, correu i contrasenya són obligatoris.'
    });
  }

  const cleanUsername = nom_usuari.trim();
  const cleanEmail = correu.trim().toLowerCase();

  if (cleanUsername.length < 3 || cleanUsername.length > 50) {
    return res.status(400).json({
      error: 'Format invàlid',
      detall: 'El nom d\'usuari ha de tenir entre 3 i 50 caràcters.'
    });
  }

  if (!EMAIL_REGEX.test(cleanEmail) || cleanEmail.length > 120) {
    return res.status(400).json({
      error: 'Format invàlid',
      detall: 'El format del correu electrònic no és vàlid.'
    });
  }

  if (contrasenya.length < 6) {
    return res.status(400).json({
      error: 'Contrasenya feble',
      detall: 'La contrasenya ha de tenir com a mínim 6 caràcters.'
    });
  }

  try {
    const duplicateCheck = await pool.query(
      'SELECT nom_usuari, correu FROM usuaris WHERE nom_usuari = $1 OR correu = $2',
      [cleanUsername, cleanEmail]
    );

    if (duplicateCheck.rows.length > 0) {
      const existing = duplicateCheck.rows[0];
      const field = existing.correu === cleanEmail ? 'correu electrònic' : 'nom d\'usuari';
      return res.status(409).json({
        error: 'Conflicte de dades',
        detall: `Aquest ${field} ja està registrat.`
      });
    }

    const saltRounds = 10;
    const contrasenyaHash = await bcrypt.hash(contrasenya, saltRounds);

    const insertQuery = `
      INSERT INTO usuaris (nom_usuari, correu, contrasenya_hash)
      VALUES ($1, $2, $3)
      RETURNING id_usuari, id_rol, nom_usuari, correu, monedes, data_registre, actiu;
    `;

    const result = await pool.query(insertQuery, [
      cleanUsername,
      cleanEmail,
      contrasenyaHash
    ]);

    const nouUsuari = result.rows[0];

    return res.status(201).json({
      missatge: 'Usuari registrat correctament',
      usuari: {
        id_usuari: nouUsuari.id_usuari,
        nom_usuari: nouUsuari.nom_usuari,
        correu: nouUsuari.correu,
        rol: 'JUGADOR',
        monedes: nouUsuari.monedes,
        data_registre: nouUsuari.data_registre
      }
    });

  } catch (err) {
    if (err.code === '23505') {
      return res.status(409).json({
        error: 'Conflicte de dades',
        detall: 'El nom d\'usuari o el correu electrònic ja existeixen.'
      });
    }

    console.error('Error a POST /api/auth/register:', err);
    return res.status(500).json({
      error: 'Error intern del servidor',
      detall: 'No s\'ha pogut completar el registre.'
    });
  }
});

module.exports = router;
