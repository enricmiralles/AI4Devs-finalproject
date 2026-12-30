## 1. Tests (docs/dev-standards/tests.md)

El código ya cumple los tres criterios. Ya hay pruebas de integración del curso ajeno al crear
(`RondasApiTests.En_un_curso_finalizado_o_ajeno_no_se_crea`) y de la lista y el detalle ajenos
(`ConsultaRondasApiTests.Las_rondas_de_otro_profesor_no_se_encuentran`).

- [ ] 1.1 CA13: comprobar además que la ronda ajena no queda creada y que un curso inexistente responde igual
- [ ] 1.2 CA8 y CA12: comprobar que una ronda y un curso inexistentes responden igual que los ajenos, y que la respuesta no trae datos
- [ ] 1.3 Ejecutar los tests de `Rondas` (unit e integración)
