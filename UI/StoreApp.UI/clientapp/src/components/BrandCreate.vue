<template>
  <div>
    <BrandEditor ref="editor" :brand-info="brandInfo"></BrandEditor>
    <v-row class="float-right mt-10 mr-5">
      <v-btn class="mr-4" color="success" @click="createBrand">Create</v-btn>
      <v-btn @click="cancel">Cancel</v-btn>
    </v-row>
  </div>
</template>

<script>
import BrandEditor from "./BrandEditor";
export default {
  name: "BrandCreate",
  components: {
    BrandEditor,
  },
  data() {
    return {
      brandInfo: {
        name: "",
        quantityHistory: [],
      },
    };
  },
  methods: {
    cancel() {
      this.$router.push({ name: "brandsList" });
    },
    createBrand() {
      this.$refs.editor.validate().then((success) => {
        if (!success) {
          return;
        }

        this.loading = true;
        this.$http.post("/api/brands/", this.brandInfo).then(() => {
          this.$router.push({ name: "brandsList" });
        });
      });
    },
  },
};
</script>

<style scoped></style>
