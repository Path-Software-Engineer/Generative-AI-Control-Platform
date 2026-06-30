# Building Projects Roadmap — Plan 6

## 🧠 Generative AI Demo Tools

Esta organización reúne los proyectos del **Plan 6 — Generative AI Demo Tools** dentro de **Building Projects**.

Este plan acompaña directamente al:

```txt id="bp6-ai-relation"
AI Engineer Plan 6 — Generative Models & Diffusion Systems
```

La idea central es construir demos visuales, tableros y herramientas pequeñas para explicar modelos generativos, representaciones, GANs, conditioning, control y evaluación de outputs.

Mientras AI Engineer profundiza en modelos generativos, latent spaces, VAEs, GANs, diffusion, denoising, conditioning y evaluación, Building Projects convierte una parte de ese aprendizaje en evidencia visible.

```txt id="bp6-core"
modelo generativo
→ representación
→ muestras
→ comparación
→ control
→ fallos
→ evaluación visual
→ README claro
```

Building Projects no reemplaza los proyectos profundos de AI Engineer.

Los acompaña con herramientas pequeñas que permitan mostrar, explicar y documentar lo aprendido.

---

# 🎯 Objetivo general

Construir herramientas visuales de Generative AI capaces de:

* Explicar qué es un modelo generativo.
* Mostrar distribución, sampling y latent space.
* Crear notas visuales sobre generación.
* Registrar progreso de entrenamiento GAN.
* Mostrar muestras generadas.
* Documentar fallos generativos.
* Comparar outputs condicionados.
* Mostrar control, alignment y limitaciones.
* Crear reportes visuales para GitHub.
* Acompañar la ruta principal sin inflar el alcance.

---

# 🔗 Regla de match del Plan 6

Building Projects hará match solo con los proyectos impares de AI Engineer.

```txt id="bp6-match-rule"
Proyecto 31 IA → Proyecto 16 Building
Proyecto 32 IA → Nada
Proyecto 33 IA → Proyecto 17 Building
Proyecto 34 IA → Nada
Proyecto 35 IA → Proyecto 18 Building
Proyecto 36 IA → Nada
```

Esto significa que este plan tendrá **3 proyectos**, no 6.

Cada proyecto Building toma como referencia la duración del proyecto IA correspondiente.

---

# 🗺️ Cronograma Plan 6

| Semana Building |                         Proyecto Building | Match IA |  Duración | Objetivo                                              |
| --------------- | ----------------------------------------: | -------: | --------: | ----------------------------------------------------- |
| 63-66           |       `16-generative-models-visual-notes` |    IA 31 | 4 semanas | Explicar modelos generativos, sampling y latent space |
| 67-71           |          `17-gan-training-progress-board` |    IA 33 | 5 semanas | Registrar muestras, pérdidas, fallos y progreso GAN   |
| 72-76           | `18-conditioned-generation-control-panel` |    IA 35 | 5 semanas | Comparar condiciones, outputs, control y alignment    |

Duración total del Plan 6:

```txt id="bp6-duration"
14 semanas
```

---

# 🧭 Filosofía de trabajo

Los modelos generativos pueden impresionar visualmente, pero eso no significa que estén bien entendidos.

Este plan existe para mostrar:

```txt id="bp6-philosophy"
qué se generó
qué condición se usó
qué cambió
qué falló
qué tan alineado estuvo el output
qué limitaciones tiene el resultado
```

Regla central:

```txt id="bp6-rule"
Generar no es suficiente.
Debo poder explicar, comparar, evaluar y reconocer fallos.
```

Un Building Project de Generative AI debe ser:

```txt id="bp6-values"
visual
comparativo
claro
explicable
documentado
terminable
```

No debe convertirse en una plataforma generativa pesada.

Debe mostrar una capacidad generativa con evidencia y criterio.

---

# 🧩 Conceptos base

## Generative Model

Un modelo generativo intenta aprender una distribución para producir ejemplos nuevos.

Puede generar:

* imágenes;
* texto;
* audio conceptual;
* datos sintéticos;
* representaciones;
* reconstrucciones;
* variaciones.

---

## Latent Space

El latent space es una representación comprimida donde el modelo organiza patrones internos.

Ejemplo:

```txt id="bp6-latent-example"
input
→ representación latente
→ sampling / interpolación
→ nuevo output
```

---

## GAN Training Progress

Un tablero de progreso GAN permite ver cómo cambian las muestras durante el entrenamiento.

Puede incluir:

* muestras por época;
* loss del generator;
* loss del discriminator;
* fallos visuales;
* colapso de modo conceptual;
* notas de estabilidad.

---

## Conditioned Generation

La generación condicionada usa una señal para dirigir el output.

Ejemplos:

* clase;
* texto;
* etiqueta;
* atributo;
* condición visual;
* guía conceptual.

---

## Alignment

Alignment en generación significa que el output se ajusta a la condición esperada.

Ejemplo:

```txt id="bp6-alignment-example"
condición: generar una imagen de zapato rojo
output: zapato rojo visible
→ buena alineación

condición: zapato rojo
output: objeto ambiguo azul
→ mala alineación
```

---

# 📁 Proyectos del Plan 6

---

## 16 — generative-models-visual-notes

### Match

```txt id="bp16-match"
AI Engineer Proyecto 31 — generative-models-foundations-lab
```

### Duración

```txt id="bp16-duration"
4 semanas
```

---

## 🧠 Descripción

Herramienta de notas visuales para explicar fundamentos de modelos generativos.

Este proyecto acompaña al proyecto de AI Engineer donde se estudian diferencias entre modelos generativos y discriminativos, latent spaces, reconstruction, sampling, interpolation y limitaciones.

Mientras AI Engineer trabaja fundamentos técnicos, este Building Project convierte esos conceptos en tarjetas visuales, diagramas y ejemplos comparativos.

La idea es mostrar:

```txt id="bp16-core"
generative vs discriminative
→ distribución
→ sampling
→ latent space
→ interpolación
→ limitaciones
→ notas visuales
```

Este proyecto no busca entrenar un modelo generativo avanzado.

Busca explicar visualmente qué significa generar.

---

## 🎯 Objetivo

Crear notas visuales que expliquen modelos generativos, sampling, distribución, latent space e interpolación.

El objetivo es explicar:

* qué diferencia a un modelo generativo;
* qué significa aprender una distribución;
* qué es sampling;
* qué es un latent space;
* qué es interpolación;
* qué limitaciones tiene la generación.

---

## 👤 Usuario objetivo

* Estudiante de Generative AI.
* AI Engineer en formación.
* Persona que quiere entender generación visualmente.
* Reclutador técnico viendo evidencia conceptual.
* Yo mismo como constructor de portafolio aplicado.

---

## 🧱 Arquitectura esperada

```txt id="bp16-architecture"
Concept Cards
      ↓
Distribution Notes
      ↓
Sampling Examples
      ↓
Latent Space Diagram
      ↓
Interpolation Visual
      ↓
Limitation Cards
      ↓
Visual Notes Portal
```

---

## 🔁 Flujo técnico

```txt id="bp16-flow"
define concepts
→ create visual cards
→ prepare examples
→ compare generation concepts
→ document limitations
→ export visual notes
```

---

## 🧩 Módulos

### Módulo 1 — Generative vs Discriminative Cards

Crear tarjetas comparativas.

Incluye:

* modelo discriminativo;
* modelo generativo;
* diferencia conceptual;
* ejemplos;
* limitaciones.

Pregunta central:

```txt id="bp16-q1"
¿Qué cambia entre clasificar y generar?
```

---

### Módulo 2 — Distribution Notes

Explicar distribución aprendida.

Incluye:

* datos observados;
* patrón;
* distribución conceptual;
* muestras posibles;
* advertencias.

Pregunta central:

```txt id="bp16-q2"
¿Qué significa que un modelo aprenda una distribución?
```

---

### Módulo 3 — Sampling Examples

Mostrar ejemplos de sampling.

Incluye:

* muestra A;
* muestra B;
* variación;
* aleatoriedad controlada;
* límites del muestreo.

Pregunta central:

```txt id="bp16-q3"
¿Cómo un modelo produce ejemplos nuevos?
```

---

### Módulo 4 — Latent Space Diagram

Crear diagrama de espacio latente.

Incluye:

* representación comprimida;
* puntos;
* cercanía conceptual;
* agrupaciones;
* advertencias.

Pregunta central:

```txt id="bp16-q4"
¿Qué representa el latent space en un modelo generativo?
```

---

### Módulo 5 — Interpolation Visual

Mostrar interpolación.

Incluye:

* punto inicial;
* punto final;
* pasos intermedios;
* transición;
* interpretación.

Pregunta central:

```txt id="bp16-q5"
¿Qué pasa cuando me muevo entre dos puntos del latent space?
```

---

### Módulo 6 — Limitation Cards

Documentar límites.

Incluye:

* muestras de baja calidad;
* outputs repetidos;
* falta de control;
* sesgo;
* evaluación difícil;
* riesgo de sobreinterpretación.

Pregunta central:

```txt id="bp16-q6"
¿Qué no debo afirmar solo porque un modelo genera algo?
```

---

## 🧪 Labs

### tec-labs

* `tec-generative-vs-discriminative-card-lab`
* `tec-distribution-visual-notes-lab`
* `tec-sampling-example-lab`
* `tec-latent-space-diagram-lab`
* `tec-interpolation-visual-lab`
* `tec-generative-limitations-card-lab`

### docs-labs

* `docs-generative-ai-storytelling-lab`
* `docs-generation-concept-template-lab`

### cloud-labs

* `cloud-generative-notes-to-gcp-storage-lab`
* `cloud-generative-notes-to-aws-s3-lab`
* `cloud-generative-notes-to-azure-blob-lab`

---

## 📊 Métricas / Evidencia

* Concept cards.
* Distribution diagram.
* Sampling examples.
* Latent space visual.
* Interpolation visual.
* Limitation cards.
* Visual notes portal.
* Capturas.
* README profesional.

---

## 🚀 Estado actual

Pendiente / por iniciar.

---

## 🧭 Ciclo de trabajo

```txt id="bp16-cycle"
Semana 1 → Generative vs discriminative, distribution notes y sampling
Semana 2 → Latent space, interpolation y visual examples
Semana 3 → Limitation cards, visual notes portal y docs-labs
Semana 4 → Cloud-labs, README, capturas y cierre
```

---

## 📌 Próximos pasos

* Definir conceptos principales.
* Crear tarjetas visuales.
* Diseñar diagrama de distribución.
* Crear ejemplos de sampling.
* Crear diagrama de latent space.
* Crear ejemplo de interpolación.
* Crear limitation cards.
* Preparar visual notes portal.
* Documentar labs.
* Agregar capturas.
* Publicar repo.

---

## ✅ Entregable final

Al terminar este proyecto debe existir:

* Visual notes de modelos generativos.
* Tarjetas generative vs discriminative.
* Distribution notes.
* Sampling examples.
* Latent space diagram.
* Interpolation visual.
* Limitation cards.
* Labs documentados.
* README profesional.
* Capturas u outputs visibles.
* Conexión clara con `generative-models-foundations-lab`.

---

## 🧭 Regla final

```txt id="bp16-rule"
Un modelo generativo no debe explicarse solo con outputs bonitos.
Debo mostrar distribución, sampling, representación, control y límites.
```

---

# 17 — gan-training-progress-board

### Match

```txt id="bp17-match"
AI Engineer Proyecto 33 — gan-image-generation-lab
```

### Duración

```txt id="bp17-duration"
5 semanas
```

---

## 🧠 Descripción

Tablero visual para registrar progreso de entrenamiento GAN.

Este proyecto acompaña al proyecto de AI Engineer donde se estudia arquitectura GAN, generator, discriminator, adversarial loop, sample tracking y failure modes.

Mientras AI Engineer profundiza en el entrenamiento técnico de GANs, este Building Project crea un tablero visual para entender cómo evolucionan muestras, pérdidas y fallos.

La idea es mostrar:

```txt id="bp17-core"
generator
→ discriminator
→ adversarial loop
→ samples
→ losses
→ failure modes
→ progress board
```

Este proyecto no busca crear un sistema generativo avanzado.

Busca demostrar que puedo registrar y explicar el progreso de entrenamiento de una GAN.

---

## 🎯 Objetivo

Crear un tablero para registrar muestras, pérdidas, fallos y evolución visual de entrenamiento GAN.

El objetivo es explicar:

* qué hace el generator;
* qué hace el discriminator;
* cómo compiten;
* cómo cambian las muestras;
* qué dicen las losses;
* qué fallos aparecen;
* qué limitaciones tiene el entrenamiento.

---

## 👤 Usuario objetivo

* Estudiante de Deep Learning.
* AI Engineer en formación.
* Persona interesada en GANs.
* Reclutador técnico viendo evidencia generativa.
* Yo mismo como constructor de portafolio visual.

---

## 🧱 Arquitectura esperada

```txt id="bp17-architecture"
Training Run
      ↓
Generator Samples
      ↓
Discriminator Notes
      ↓
Loss Logs
      ↓
Sample Gallery
      ↓
Failure Mode Cards
      ↓
Progress Board
```

---

## 🔁 Flujo técnico

```txt id="bp17-flow"
run or simulate training
→ collect samples
→ log losses
→ compare epochs
→ identify failures
→ create progress cards
→ export board
```

---

## 🧩 Módulos

### Módulo 1 — GAN Concept Cards

Crear tarjetas de concepto.

Incluye:

* generator;
* discriminator;
* adversarial training;
* real vs fake;
* loop de entrenamiento.

Pregunta central:

```txt id="bp17-q1"
¿Cómo aprende una GAN mediante competencia?
```

---

### Módulo 2 — Sample Gallery

Crear galería de muestras.

Incluye:

* muestras por época;
* comparación visual;
* mejora o degradación;
* notas.

Pregunta central:

```txt id="bp17-q2"
¿Cómo cambian las muestras durante el entrenamiento?
```

---

### Módulo 3 — Loss Logs

Registrar pérdidas.

Incluye:

* generator loss;
* discriminator loss;
* curva;
* estabilidad;
* interpretación cuidadosa.

Pregunta central:

```txt id="bp17-q3"
¿Qué puedo y qué no puedo concluir mirando las losses?
```

---

### Módulo 4 — Epoch Comparison

Comparar etapas.

Incluye:

* inicio;
* mitad;
* final;
* muestras representativas;
* diferencias visibles;
* notas de calidad.

Pregunta central:

```txt id="bp17-q4"
¿El modelo está mejorando visualmente o solo está generando ruido distinto?
```

---

### Módulo 5 — Failure Mode Cards

Documentar fallos.

Puede incluir:

* mode collapse;
* muestras borrosas;
* outputs repetidos;
* entrenamiento inestable;
* discriminator dominante;
* generator débil.

Pregunta central:

```txt id="bp17-q5"
¿Qué fallos son comunes al entrenar GANs?
```

---

### Módulo 6 — Progress Board

Crear tablero final.

Puede ser:

* Streamlit simple;
* notebook visual;
* `dashboard/README.md`;
* HTML ligero.

Debe mostrar:

* muestras;
* losses;
* comparación por épocas;
* fallos;
* conclusión.

Pregunta central:

```txt id="bp17-q6"
¿Puede alguien entender la evolución de la GAN sin leer el código?
```

---

## 🧪 Labs

### tec-labs

* `tec-gan-concept-card-lab`
* `tec-generator-sample-gallery-lab`
* `tec-loss-log-visualization-lab`
* `tec-epoch-comparison-lab`
* `tec-gan-failure-mode-card-lab`
* `tec-progress-board-lab`

### docs-labs

* `docs-gan-training-storytelling-lab`
* `docs-generative-failure-report-template-lab`

### cloud-labs

* `cloud-gan-samples-to-gcp-storage-lab`
* `cloud-gan-samples-to-aws-s3-lab`
* `cloud-gan-samples-to-azure-blob-lab`

---

## 📊 Métricas / Evidencia

* Sample gallery.
* Generator loss.
* Discriminator loss.
* Epoch comparison.
* Failure mode cards.
* Progress board.
* Capturas.
* README profesional.

---

## 🚀 Estado actual

Pendiente / por iniciar.

---

## 🧭 Ciclo de trabajo

```txt id="bp17-cycle"
Semana 1 → GAN concept cards, sample logging y estructura del board
Semana 2 → Sample gallery, loss logs y comparación por épocas
Semana 3 → Failure mode cards y visual report
Semana 4 → Progress board, docs-labs y capturas
Semana 5 → Cloud-labs, README final y cierre
```

---

## 📌 Próximos pasos

* Definir si las muestras serán reales o simuladas.
* Crear tarjetas generator/discriminator.
* Crear sample gallery.
* Registrar losses.
* Comparar épocas.
* Crear failure mode cards.
* Crear progress board.
* Documentar labs.
* Agregar capturas.
* Publicar repo.

---

## ✅ Entregable final

Al terminar este proyecto debe existir:

* GAN training progress board.
* Concept cards.
* Sample gallery.
* Loss logs.
* Epoch comparison.
* Failure mode cards.
* Labs documentados.
* README profesional.
* Capturas u outputs visibles.
* Conexión clara con `gan-image-generation-lab`.

---

## 🧭 Regla final

```txt id="bp17-rule"
Una GAN no se entiende solo viendo una muestra final.
Debo observar su progreso, sus losses, sus fallos y su estabilidad.
```

---

# 18 — conditioned-generation-control-panel

### Match

```txt id="bp18-match"
AI Engineer Proyecto 35 — conditioned-generation-control-lab
```

### Duración

```txt id="bp18-duration"
5 semanas
```

---

## 🧠 Descripción

Panel visual para comparar generación condicionada, control, outputs y alignment.

Este proyecto acompaña al proyecto de AI Engineer donde se estudian fundamentos de conditioning, class/text conditioning, guidance, controlled output evaluation y limitaciones.

Mientras AI Engineer profundiza en control generativo, este Building Project crea una herramienta visual para comparar cómo cambian los outputs cuando cambia la condición.

La idea es mostrar:

```txt id="bp18-core"
condición
→ generación
→ output
→ comparación
→ alignment
→ failure notes
→ control panel
```

Este proyecto no busca construir un generador avanzado.

Busca demostrar que puedo evaluar outputs condicionados de forma visual y responsable.

---

## 🎯 Objetivo

Crear un panel donde se comparen condiciones, outputs, alignment y fallos.

El objetivo es explicar:

* qué condición se usó;
* qué output se generó;
* si el output siguió la condición;
* qué cambió entre condiciones;
* qué falló;
* qué limitaciones tiene el control generativo.

---

## 👤 Usuario objetivo

* Estudiante de Generative AI.
* AI Engineer en formación.
* Persona interesada en modelos generativos controlados.
* Reclutador técnico viendo evidencia de evaluación generativa.
* Yo mismo como constructor de portafolio visual.

---

## 🧱 Arquitectura esperada

```txt id="bp18-architecture"
Condition Input
      ↓
Generation Output
      ↓
Output Cards
      ↓
Alignment Check
      ↓
Comparison View
      ↓
Failure Notes
      ↓
Control Panel
```

---

## 🔁 Flujo técnico

```txt id="bp18-flow"
define conditions
→ generate or collect outputs
→ compare outputs
→ check alignment
→ document failures
→ export control panel
```

---

## 🧩 Módulos

### Módulo 1 — Condition Set

Definir condiciones.

Puede incluir:

* clase;
* texto;
* atributo;
* estilo;
* guía conceptual;
* condición esperada.

Pregunta central:

```txt id="bp18-q1"
¿Qué información uso para controlar la generación?
```

---

### Módulo 2 — Output Gallery

Crear galería de outputs.

Incluye:

* output generado;
* condición usada;
* variación;
* metadata;
* notas.

Pregunta central:

```txt id="bp18-q2"
¿Qué se generó bajo cada condición?
```

---

### Módulo 3 — Alignment Check

Evaluar alineación.

Incluye:

* condición esperada;
* output observado;
* alineado / parcialmente alineado / no alineado;
* razón;
* advertencia.

Pregunta central:

```txt id="bp18-q3"
¿El output realmente siguió la condición?
```

---

### Módulo 4 — Comparison View

Comparar condiciones.

Incluye:

* condición A vs condición B;
* outputs;
* diferencias visuales;
* consistencia;
* control.

Pregunta central:

```txt id="bp18-q4"
¿Qué cambia cuando cambio la condición?
```

---

### Módulo 5 — Failure Notes

Documentar fallos.

Incluye:

* condición ignorada;
* output ambiguo;
* baja calidad;
* inconsistencia;
* sesgo;
* falta de control.

Pregunta central:

```txt id="bp18-q5"
¿Qué fallos muestran que el control generativo no es perfecto?
```

---

### Módulo 6 — Control Panel

Crear panel final.

Puede ser:

* Streamlit simple;
* notebook visual;
* `dashboard/README.md`;
* HTML ligero.

Debe mostrar:

* condiciones;
* outputs;
* comparación;
* alignment;
* fallos;
* conclusiones.

Pregunta central:

```txt id="bp18-q6"
¿Puede alguien ver cómo la condición afecta el output sin abrir el código?
```

---

## 🧪 Labs

### tec-labs

* `tec-condition-set-lab`
* `tec-output-gallery-lab`
* `tec-alignment-check-lab`
* `tec-condition-comparison-lab`
* `tec-generation-failure-notes-lab`
* `tec-control-panel-lab`

### docs-labs

* `docs-conditioned-generation-storytelling-lab`
* `docs-generative-alignment-report-template-lab`

### cloud-labs

* `cloud-conditioned-outputs-to-gcp-storage-lab`
* `cloud-conditioned-outputs-to-aws-s3-lab`
* `cloud-conditioned-outputs-to-azure-blob-lab`

---

## 📊 Métricas / Evidencia

* Condiciones probadas.
* Outputs generados.
* Alignment labels.
* Comparison table.
* Failure notes.
* Output gallery.
* Control panel.
* Capturas.
* README profesional.

---

## 🚀 Estado actual

Pendiente / por iniciar.

---

## 🧭 Ciclo de trabajo

```txt id="bp18-cycle"
Semana 1 → Condition set, output gallery y primeras comparaciones
Semana 2 → Alignment check y comparison view
Semana 3 → Failure notes y control panel base
Semana 4 → Docs-labs, visual report y capturas
Semana 5 → Cloud-labs, README final y cierre
```

---

## 📌 Próximos pasos

* Definir condiciones.
* Generar o recolectar outputs.
* Crear output gallery.
* Crear alignment labels.
* Comparar condiciones.
* Documentar fallos.
* Crear control panel.
* Agregar capturas.
* Documentar labs.
* Publicar repo.

---

## ✅ Entregable final

Al terminar este proyecto debe existir:

* Conditioned generation control panel.
* Condition set.
* Output gallery.
* Alignment check.
* Comparison view.
* Failure notes.
* Labs documentados.
* README profesional.
* Capturas u outputs visibles.
* Conexión clara con `conditioned-generation-control-lab`.

---

## 🧭 Regla final

```txt id="bp18-rule"
Controlar generación no significa que el modelo siempre obedeció.
Debo comparar condición, output, alignment y fallos.

La generación responsable muestra tanto aciertos como límites.
```

---

# 🧱 Ciclo general de cada proyecto

Cada proyecto del Plan 6 sigue este ciclo:

```txt id="bp6-cycle-general"
1. Definir demo generativa.
2. Definir usuario.
3. Definir qué debe entenderse.
4. Elegir ejemplos pequeños.
5. Crear README inicial.
6. Crear estructura mínima.
7. Crear primera visualización.
8. Agregar tarjetas explicativas.
9. Crear labs pequeños.
10. Probar si aplica.
11. Documentar decisiones.
12. Agregar capturas.
13. Preparar demo o evidencia.
14. Escribir aprendizajes.
15. Definir limitaciones.
16. Definir siguiente paso.
17. Publicar en GitHub.
18. Conectar con el proyecto IA correspondiente.
```

---

# 🗂️ Estructura recomendada del repositorio

```txt id="bp6-repo-structure"
Generative-AI-Demo-Tools/
├── 16-generative-models-visual-notes/
│   ├── data/
│   ├── src/
│   ├── reports/
│   ├── visuals/
│   ├── dashboard/
│   ├── docs/
│   ├── labs/
│   ├── scripts/
│   └── README.md
│
├── 17-gan-training-progress-board/
│   ├── data/
│   ├── src/
│   ├── reports/
│   ├── samples/
│   ├── dashboard/
│   ├── docs/
│   ├── labs/
│   └── README.md
│
├── 18-conditioned-generation-control-panel/
│   ├── data/
│   ├── src/
│   ├── reports/
│   ├── outputs/
│   ├── dashboard/
│   ├── docs/
│   ├── labs/
│   └── README.md
│
└── README.md
```

---

# 📊 Nivel esperado al terminar Plan 6

| Área                               | Nivel esperado |
| ---------------------------------- | -------------: |
| Explicación de modelos generativos |           8/10 |
| Generative vs discriminative       |           8/10 |
| Sampling conceptual                |           8/10 |
| Latent space visual                |           8/10 |
| Interpolation visual               |           8/10 |
| GAN training storytelling          |           8/10 |
| Sample gallery                     |         8.5/10 |
| Failure mode documentation         |         8.5/10 |
| Conditioned generation             |           8/10 |
| Alignment check                    |           8/10 |
| Control panel design               |           8/10 |
| Generative limitation notes        |         8.5/10 |
| README profesional                 |         8.5/10 |
| Evidencia visual de aprendizaje    |           9/10 |

---

# 🧠 Resultado esperado del Plan 6

Al completar este plan, podré decir:

```txt id="bp6-result"
Sé explicar modelos generativos de forma visual.
Sé mostrar distribución, sampling y latent space.
Sé documentar progreso de entrenamiento GAN.
Sé registrar muestras, losses y fallos.
Sé comparar generación condicionada.
Sé evaluar alignment y limitaciones.
Sé crear herramientas visuales para entender generación.
Sé convertir Generative AI en evidencia clara y responsable.
```

---

# 🧭 Regla final de avance

```txt id="bp6-final-rule"
Generar no es suficiente.
Debo explicar qué cambió, qué obedeció, qué falló y qué límite tiene.

Un buen demo generativo muestra aciertos y errores.
```

Frase guía:

```txt id="bp6-final-phrase"
AI Engineer me enseña los modelos generativos.
Building Projects me obliga a mostrarlos, compararlos y evaluarlos visualmente.
```

---

# 👤 Autor

**Jean Franck Loa Rojas**

Building Projects Path Builder
Generative AI • GANs • Latent Space • Conditioned Generation • Visual Evaluation • Technical Storytelling
