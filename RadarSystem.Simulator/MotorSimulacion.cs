using System;
using System.Collections.Generic;
using System.Numerics;
using RadarSystem.Core.Entities;
using RadarSystem.Simulator.Noise;
using RadarSystem.Simulator.Threat;

namespace RadarSystem.Simulator;

public class MotorFisico
{
    private readonly List<AmenazaAerea> _amenazas = [];

    public MotorFisico()
    {
        // Forzamos un GUID específico para las pruebas del laboratorio:
        // En la consola se va a ver clarito que termina en "0001" (Dron) y "0002" (Misil)
        var idDron = new Guid("11111111-1111-1111-1111-111111111111");
        var idMisil = new Guid("22222222-2222-2222-2222-222222222222");

        // Instanciamos el Dron concreto
        var dron = new AmenazaDron(new Vector3(1000f, 1000f, 150f), new Vector3(15f, 10f, 0f))
        {
            Id = idDron
        };
        _amenazas.Add(dron);

        // Instanciamos el Misil concreto.
        // Como el misil calcula su rumbo dinámicamente hacia un objetivo, definimos el objetivo
        // y la velocidad escalar correspondientes para que resulte exactamente en el vector (-80, 40, -5).
        var velMisil = new Vector3(-80f, 40f, -5f);
        var posMisil = new Vector3(5000f, 2000f, 800f);

        var misil = new AmenazaMisil(posMisil, posMisil + velMisil * 1000f, velMisil.Length())
        {
            Id = idMisil
        };
        _amenazas.Add(misil);
    }

    public void ActualizarPosiciones(float deltaTime)
    {
        foreach (var amenaza in _amenazas)
        {
            // Aplicamos comportamiento táctico y actualizamos la física encapsulada.
            // Posicion y Velocidad tienen protected set y deben actualizarse por sus métodos correspondientes.
            amenaza.ApplyTacticalBehavior(deltaTime);
            amenaza.UpdatePhysics(deltaTime);
        }
    }

    public List<(AmenazaAerea Real, Vector3 Sucio)> GenerarLecturasConRuido()
    {
        var lecturas = new List<(AmenazaAerea Real, Vector3 Sucio)>();
        foreach (var amenaza in _amenazas)
        {
            Vector3 posicionSucia = SimuladorSensorRadar.GenerarDeteccionRuidosa(amenaza);
            lecturas.Add((amenaza, posicionSucia));
        }
        return lecturas;
    }
}