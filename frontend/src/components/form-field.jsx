import clsx from "clsx";
import css from "@components/form-field.module.css";
import Select from "react-select";

const getFieldErrorText = (field) => {
  if(field.state.meta.isTouched && !field.state.meta.isValid){
    return field.state.meta.errors.join(', ');
  }
}

const InputComponent = ({field, type, isLoading, ...properties}) => {
  if(type === 'select'){
    return <Select
      value={field.state.value}
      isMulti
      isLoading={isLoading}
      name={field.name}
      onBlur={field.handleBlur}
      onChange={(value) => field.handleChange(value)}
      {...properties}
    />
  }
  if(type === 'textarea'){
    return <textarea
      name={field.name}
      value={field.state.value}
      onBlur={field.handleBlur}
      onChange={(event) => field.handleChange(event.target.value)}
      {...properties}
    />
  }
  if(type === 'checkbox'){
    console.log(field.state.value)
    return <input
      type={type}
      value={'1'}
      name={field.name}
      checked={field.state.value === '1'}
      onBlur={field.handleBlur}
      onChange={(event) => {
        field.handleChange(event.target.checked ? '1' : '0');
      }}
      {...properties}
    />
  }
  return <input
    type={type}
    name={field.name}
    value={field.state.value}
    onBlur={field.handleBlur}
    onChange={(event) => field.handleChange(event.target.value)}
    {...properties}
  />
}

const FormField = ({
                     label,
                     field,
                     type = 'input',
  style,
    ...properties
                   }) => {
  const fieldErrorText = getFieldErrorText(field)
  const fieldHasError = !!fieldErrorText;

  return (
    <label className={clsx(css.formField, fieldHasError && css.hasError)} style={style}>
      <span>{label}</span>
      <InputComponent
        type={type}
        field={field}
        {...properties}
      />
      {fieldHasError && (
        <em>{fieldErrorText}</em>
      )}
    </label>
  )
}

export default FormField
