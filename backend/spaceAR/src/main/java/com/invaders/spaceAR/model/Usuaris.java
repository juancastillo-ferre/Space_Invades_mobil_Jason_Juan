package com.invaders.spaceAR.model;

import jakarta.persistence.*;

@Entity
@Table(name = "usuaris")
public class Usuari {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "id_usuari")
    private Integer idUsuari;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "id_rol", nullable = false)
    private Rol rol;

    @Column(name = "nom_usuari", nullable = false, unique = true, length = 50)
    private String nomUsuari;

    @Column(name = "correu", nullable = false, unique = true, length = 120)
    private String correu;

    @Column(name = "contrasenya_hash", nullable = false, length = 255)
    private String contrasenyaHash;

    @Column(name = "monedes", nullable = false)
    private int monedes = 0;

    @Column(name = "data_registre", nullable = false, updateable = false)
    private OffsetDateTime dataRegistre = OffsetDateTime.now();

    @Column(name = "actiu", nullable = false)
    private boolean actiu = true;

    protected Usuari() {

    }

    public Usuari(Rol rol, String nomUsuari, String correu, String contrasenyaHash) {
        this.rol = rol;
        this.nomUsuari = nomUsuari;
        this.correu = correu;
        this.contrasenyaHash = contrasenyaHash;
    }

    // Getters

    public Integer getIdUsuari() {
        return idUsuari;
    }

    public Rol getRol() {
        return rol;
    }

    public String getNomUsuari() {
        return nomUsuari;
    }

    public String getCorreu() {
        return correu;
    }

    public String getContrasenyaHash() {
        return contrasenyaHash;
    }

    public int getMonedes() {
        return monedes;
    }

    public OffsetDateTime getDataRegistre() {
        return dataRegistre;
    }

    public boolean isActiu() {
        return actiu;
    }

    // Setters

    public void setRol(Rol rol) {
        this.rol = rol;
    }

    public void setNomUsuari(String nomUsuari) {
        this.nomUsuari = nomUsuari;
    }

    public void setCorreu(String correu) {
        this.correu = correu;
    }

    public void setContrasenyaHash(String contrasenyaHash) {
        this.contrasenyaHash = contrasenyaHash;
    }

    public void setMonedes(int monedes) {
        this.monedes = monedes;
    }

    public void setActiu(boolean actiu) {
        this.actiu = actiu;
    }

    // equals/hashCode

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof Usuari usuari)) return false;
        return idUsuari != null && idUsuari.equals(usuari.idUsuari);
    }

    @Override
    public int hashCode() {
        return getClass().hashCode();
    }

    // toString

    @Override
    public String toString() {
        return "Usuari{idUsuari=" + idUsuari
                + ", nomUsuari=" + nomUsuari + '\''
                + ", correu=" + correu + '\''
                + ", rol=" + (rol != null ? rol.getNom() : null)
                + ", monedes=" + monedes
                + "actiu=" + actiu
                + '}';

}