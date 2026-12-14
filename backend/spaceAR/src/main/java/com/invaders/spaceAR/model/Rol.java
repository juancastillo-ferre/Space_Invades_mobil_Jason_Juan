package com.invaders.spaceAR.model;

import jakarta.persistence.*;

@Entity
@Table(name = "rols")
public class Rol {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "id_rol")
    private Integer idRol;

    @Column(name = "nom", nullable = false, unique = true, length = 50)
    private String nom;

    @Column(name = "descripcio", columnDefinition = "text")
    private String descripcio;

    protected Rol() {
    }

    public Rol(String nom, String descripcio) {
        this.nom = nom;
        this.descripcio = descripcio;
    }

    public Integer getIdRol() {
        return idRol;
    }

    public String getNom() {
        return nom;
    }

    public void setNom(String nom) {
        this.nom = nom;
    }

    public String getDescripcio() {
        return descripcio;
    }

    public void setDescripcio(String descripcio) {
        this.descripcio = descripcio;
    }

    
}
