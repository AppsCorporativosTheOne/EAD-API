-- Campos usados pelo EAD (vínculo explícito com estudantes + auditoria de login).
-- Execute uma vez no MySQL se ainda não existirem (ajuste o schema se necessário).

ALTER TABLE `usuarios_ead`
  ADD COLUMN `estudante_id` int NULL DEFAULT NULL AFTER `primeiro_acesso`,
  ADD COLUMN `ultimo_acesso` datetime(6) NULL DEFAULT NULL AFTER `estudante_id`;

-- Opcional: FK (comente se houver usuários sem estudante ainda)
-- ALTER TABLE `usuarios_ead`
--   ADD CONSTRAINT `fk_usuarios_ead_estudante` FOREIGN KEY (`estudante_id`) REFERENCES `estudantes` (`id`) ON DELETE SET NULL ON UPDATE CASCADE;
