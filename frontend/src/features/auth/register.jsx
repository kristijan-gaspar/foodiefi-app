import {useForm} from "@tanstack/react-form";
import FormField from "@components/form-field.jsx";
import {getErrorEmail, getErrorEndsWith, getErrorMinLength} from "@utils/validators.js";
import useFetch from "@/hooks/use-fetch.js";
import {URL_AUTH_REGISTER} from "@utils/urls.js";
import Button from "@components/button.jsx";
import css from "@features/auth/form.module.css"
import {useNavigate} from "react-router";

const FIELD_NAMES = {
  name: 'name',
  username: 'username',
  email: 'email',
  password: 'password',
  confirmPassword: 'confirmPassword',
  disclaimer: 'disclaimer',
  terms: 'terms',
  privacy: 'privacy',
}

const Register = () => {
  const doFetch = useFetch();
  const navigate = useNavigate();

  const form = useForm({
    defaultValues: {
      [FIELD_NAMES.name]: '',
      [FIELD_NAMES.username]: '',
      [FIELD_NAMES.email]: '',
      [FIELD_NAMES.password]: '',
      [FIELD_NAMES.confirmPassword]: '',
      [FIELD_NAMES.disclaimer]: 0,
      [FIELD_NAMES.terms]: 0,
      [FIELD_NAMES.privacy]: 0,
    },
    onSubmit: async ({value}) => {
      const response = await doFetch(
        URL_AUTH_REGISTER,
        {method: 'POST', values: value},
        )

      if(response.success){
        navigate('/login')
      }
      // Do something with form data
      console.log(response)
    },
  })

  return (
    <>
      <h1 className={css.title}>Register</h1>
      <form
        onSubmit={(event) => {
          event.preventDefault()
          event.stopPropagation()
          form.handleSubmit()
        }}
      >
        <form.Field
          name={FIELD_NAMES.name}
          validators={{
            onChange: ({value}) => getErrorMinLength(value, 3),
          }}
          children={(field) => (
            <FormField
              label="Name"
              field={field}
            />
          )}
        />
        <form.Field
          name={FIELD_NAMES.username}
          validators={{
            onChange: ({value}) => getErrorMinLength(value, 3),
          }}
          children={(field) => (
            <FormField
              label="Username"
              field={field}
            />
          )}
        />
        <form.Field
          name={FIELD_NAMES.email}
          validators={{
            onChange: ({value}) => {
              const emailError = getErrorEmail(value);
              if (emailError) {
                return emailError
              }
              const endsWithError = getErrorEndsWith(value, '@algebra.hr')
              if (endsWithError) {
                return endsWithError
              }
            },
          }}
          children={(field) => (
            <FormField
              label="Email"
              field={field}
            />
          )}
        />
        <form.Field
          name={FIELD_NAMES.password}
          validators={{
            onChange: ({value}) => getErrorMinLength(value, 3),
          }}
          children={(field) => (
            <FormField
              label="Password"
              field={field}
              type="password"
            />
          )}
        />
        <form.Field
          name={FIELD_NAMES.confirmPassword}
          validators={{
            onChangeListenTo: [FIELD_NAMES.password],
            onChange: ({value, fieldApi}) => {
              if (value !== fieldApi.form.getFieldValue(FIELD_NAMES.password)) {
                return 'Passwords do not match'
              }
            },
          }}
          children={(field) => (
            <FormField
              label="Confirm Password"
              field={field}
              type="password"
            />
          )}
        />
        <form.Field
          name={FIELD_NAMES.privacy}
          validators={{
            onChange: ({value}) => {
              if (value !== '1') {
                return 'Privacy policy must be accepted'
              }
            },
          }}
          children={(field) => (
            <FormField
              label="Accept Privacy Policy"
              field={field}
              type="checkbox"
            />
          )}
        />
        <form.Field
          name={FIELD_NAMES.disclaimer}
          validators={{
            onChange: ({value}) => {
              if (value !== '1') {
                return 'Disclaimer must be read'
              }
            },
          }}
          children={(field) => (
            <FormField
              label="Read Disclaimer"
              field={field}
              type="checkbox"
            />
          )}
        />
        <form.Field
          name={FIELD_NAMES.terms}
          validators={{
            onChange: ({value}) => {
              if (value !== '1') {
                return 'Terms and conditions must be accepted'
              }
            },
          }}
          children={(field) => (
            <FormField
              label="Accept Terms and conditons"
              field={field}
              type="checkbox"
            />
          )}
        />
        <form.Subscribe
          selector={(state) => [state.canSubmit, state.isSubmitting]}
          children={([canSubmit, isSubmitting]) => (
            <Button type="submit" disabled={!canSubmit} loading={isSubmitting} color='primary'>
              Register
            </Button>
          )}
        />
      </form>
    </>
  )
}

export default Register
