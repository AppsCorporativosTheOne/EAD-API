-- Cobranças EAD (parcelas únicas ou de série recorrente). Executar no MySQL acadêmico.
CREATE TABLE IF NOT EXISTS ead_cobranca_parcelas (
  id BIGINT NOT NULL AUTO_INCREMENT,
  estudante_id INT NOT NULL,
  curso_academico_id INT NOT NULL,
  grupo_id CHAR(36) NOT NULL,
  tipo_cobranca TINYINT NOT NULL COMMENT '0=unica,1=recorrente',
  indice_parcela INT NOT NULL,
  titulo VARCHAR(200) NOT NULL,
  valor_centavos BIGINT NULL,
  data_vencimento_utc DATE NOT NULL,
  administrador_marcou_pago TINYINT(1) NOT NULL DEFAULT 0,
  data_pago_utc DATETIME NULL,
  calendario_evento_id VARCHAR(32) NULL,
  criado_em_utc DATETIME NOT NULL,
  atualizado_em_utc DATETIME NULL,
  PRIMARY KEY (id),
  KEY ix_ead_cob_estudante (estudante_id),
  KEY ix_ead_cob_curso (curso_academico_id),
  KEY ix_ead_cob_venc (data_vencimento_utc),
  KEY ix_ead_cob_grupo (grupo_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
