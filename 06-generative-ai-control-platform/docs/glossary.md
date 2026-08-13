# Generative systems glossary

- **Artifact manifest:** small versioned metadata document identifying content, provenance and integrity hash; not a model checkpoint.
- **Conditioning:** information that guides generation. Guidance does not guarantee obedience or correctness.
- **Controlled reference fixture:** deterministic teaching evidence authored for this repository; never equivalent to measured model output.
- **Controlled evidence replay:** idempotent selection of an allowlisted reference artifact while persisting the requested controls, provenance and safety limitation; not generative-model execution.
- **Diffusion model:** model that learns a reverse denoising process associated with a defined forward corruption process.
- **Discriminator:** GAN network trained to distinguish reference observations from generated candidates.
- **Generator:** GAN network mapping a latent input to a candidate observation.
- **Imported experiment:** future evidence kind reserved for measurements produced outside this control platform and accepted through a reviewed provenance workflow.
- **Latent representation:** compressed or structured internal representation; geometric proximity does not guarantee semantic identity.
- **Provenance:** traceable origin, version and integrity information for evidence.
- **Reparameterization:** VAE technique that separates random noise from learned distribution parameters so gradients can flow.
- **Safety note:** documented risk, control and remaining limitation; never an absolute guarantee.
- **Visual note:** editorial explanation backed by a controlled manifest. It is not evidence of a model execution.
- **Worker:** future out-of-process runtime responsible for controlled ML work; its message/adapter seam exists, but no worker loop is active through Sprint 3.
