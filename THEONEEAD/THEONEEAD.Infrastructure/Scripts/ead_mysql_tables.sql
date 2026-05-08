-- Script complementar: tabelas EAD no mesmo banco MySQL do sistema acadêmico.
-- Ajuste o nome do schema/banco conforme seu ambiente.

CREATE TABLE IF NOT EXISTS curso_ead (
  id INT NOT NULL AUTO_INCREMENT,
  curso_id INT NOT NULL,
  nome VARCHAR(500) NOT NULL,
  sequencial TINYINT(1) NOT NULL DEFAULT 0,
  PRIMARY KEY (id),
  UNIQUE KEY uk_curso_ead_curso_id (curso_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS disciplinas_ead (
  id INT NOT NULL AUTO_INCREMENT,
  curso_ead_id INT NOT NULL,
  nome VARCHAR(500) NOT NULL,
  ordem INT NOT NULL DEFAULT 0,
  PRIMARY KEY (id),
  KEY ix_disciplinas_ead_curso (curso_ead_id, ordem),
  CONSTRAINT fk_disciplinas_curso_ead FOREIGN KEY (curso_ead_id) REFERENCES curso_ead (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS conteudos_ead (
  id INT NOT NULL AUTO_INCREMENT,
  disciplina_ead_id INT NOT NULL,
  titulo VARCHAR(500) NOT NULL,
  tipo INT NOT NULL,
  url_video VARCHAR(2000) NULL,
  url_slides VARCHAR(2000) NULL,
  conteudo_texto LONGTEXT NULL,
  ordem INT NOT NULL DEFAULT 0,
  duracao_segundos INT NULL,
  PRIMARY KEY (id),
  KEY ix_conteudos_disciplina (disciplina_ead_id, ordem),
  CONSTRAINT fk_conteudos_disciplina FOREIGN KEY (disciplina_ead_id) REFERENCES disciplinas_ead (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS dependencias_ead (
  id INT NOT NULL AUTO_INCREMENT,
  origem_id INT NOT NULL,
  destino_id INT NOT NULL,
  tipo INT NOT NULL,
  PRIMARY KEY (id),
  KEY ix_dep_destino (tipo, destino_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
