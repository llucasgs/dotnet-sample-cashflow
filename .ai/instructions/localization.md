# Localization Instructions

The supported cultures are `pt-BR` (default), `ar-SA`, `bn-BD`, `de-DE`, `en-US`, `es-ES`, `fr-FR`, `he-IL`, `hi-IN`, `id-ID`, `it-IT`, `ja-JP`, `ko-KR`, `ru-RU`, and `zh-CN`.
Every resource change must be applied to all 15 files:

- `src/AppProject.Resources/Resource.resx` (Brazilian Portuguese, the default culture);
- `src/AppProject.Resources/Resource.<culture>.resx` for each of the other 14 cultures.

Preserve existing comments, logical grouping, order, indentation, and XML
characteristics. Keep forms in their own groups while keeping shared validation
and menu entries grouped according to the existing convention.

Use the existing `<Module>_<Context>_<Element>` key convention. Use `{{}}` rather
than `{}` when reserving literal placeholder text so the resource parser preserves
it. Never hardcode new user-facing text when a resource key should be used.
